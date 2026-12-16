using System.Globalization;
using System.Text.RegularExpressions;

namespace ShopNow.Api;

public sealed record OrderRequest(SortedDictionary<string, decimal> Prices, decimal Total, Address Address)
{
    /// <summary>Huella de los valores, sin depender del orden de los campos del JSON.</summary>
    public string Fingerprint => System.Text.Json.JsonSerializer.Serialize(new { Prices, Total, Address });
}

/// <summary>
/// Cada operación se ejecuta completa bajo un único candado, lo que equivale a transacciones en serie.
/// Trabaja en memoria y, si hay almacenamiento, guarda cada cambio antes de responder.
/// </summary>
public sealed class Store(Rules rules, IStorage? storage = null)
{
    sealed record KeyEntry(string Fingerprint, Guid? OrderId, DateTimeOffset CreatedAt);

    static readonly Comparer<string> ById = Comparer<string>.Create(CompareIds);

    readonly object _lock = new();
    readonly SortedDictionary<string, Product> _products = new(ById);
    readonly Dictionary<string, Customer> _customers = [];
    readonly Dictionary<string, Dictionary<string, int>> _carts = [];
    readonly Dictionary<Guid, Order> _orders = [];
    readonly Dictionary<string, List<Order>> _ordersByCustomer = [];
    readonly Dictionary<string, Order> _pending = [];
    readonly Dictionary<(string Customer, string Operation, string Key), KeyEntry> _keys = [];
    long _sequence;
    DateTimeOffset? _frozen;
    bool _failAfterReserve;

    // Lo que cambió desde el último guardado
    readonly HashSet<string> _changedProducts = [];
    readonly HashSet<string> _changedCarts = [];
    readonly HashSet<Order> _changedOrders = [];
    readonly List<KeyRecord> _changedKeys = [];

    public Rules Rules => rules;

    DateTimeOffset Now => _frozen ?? DateTimeOffset.UtcNow;

    static int CompareIds(string a, string b)
    {
        var c = long.Parse(a[1..]).CompareTo(long.Parse(b[1..]));
        return c != 0 ? c : string.CompareOrdinal(a, b);
    }

    // ---------- Almacenamiento ----------

    /// <summary>Carga los datos guardados. Devuelve false si no hay ninguno.</summary>
    public bool Restore()
    {
        lock (_lock)
        {
            if (storage?.Load() is not { } data) return false;
            Clear();
            foreach (var c in data.Customers) _customers[c.Id] = c;
            foreach (var p in data.Products) _products[p.Id] = p;
            foreach (var (customer, items) in data.Carts) _carts[customer] = items;
            foreach (var o in data.Orders.OrderBy(o => o.Sequence)) Index(o);
            foreach (var k in data.Keys) _keys[(k.Customer, k.Operation, k.Key)] = new(k.Fingerprint, k.OrderId, k.CreatedAt);
            _sequence = data.Orders.Select(o => o.Sequence).DefaultIfEmpty(0).Max();
            return true;
        }
    }

    void Clear()
    {
        _products.Clear(); _carts.Clear(); _orders.Clear(); _ordersByCustomer.Clear(); _pending.Clear(); _keys.Clear(); _customers.Clear();
        ForgetChanges();
    }

    void ForgetChanges()
    {
        _changedProducts.Clear(); _changedCarts.Clear(); _changedOrders.Clear(); _changedKeys.Clear();
    }

    /// <summary>Guarda los cambios. Si el almacenamiento falla, la memoria vuelve a lo último guardado.</summary>
    void Persist()
    {
        if (storage is null) { ForgetChanges(); return; }
        if (_changedProducts.Count + _changedCarts.Count + _changedOrders.Count + _changedKeys.Count == 0) return;
        Save(new([], _changedProducts.Select(id => _products[id]).ToList(), _changedCarts.ToDictionary(c => c, Cart), [.. _changedOrders], [.. _changedKeys]));
    }

    void PersistAll() => Save(new([.. _customers.Values], [.. _products.Values], _carts, [.. _orders.Values],
        _keys.Select(k => new KeyRecord(k.Key.Customer, k.Key.Operation, k.Key.Key, k.Value.Fingerprint, k.Value.OrderId, k.Value.CreatedAt)).ToList()) { ReplaceAll = true });

    void Save(Batch batch)
    {
        try { storage?.Save(batch); }
        catch { Restore(); throw; }
        finally { ForgetChanges(); }
    }

    void SetKey(string customer, string operation, string key, string fingerprint, Guid? orderId)
    {
        _keys[(customer, operation, key)] = new(fingerprint, orderId, Now);
        _changedKeys.Add(new(customer, operation, key, fingerprint, orderId, Now));
    }

    // ---------- Catálogo ----------

    public (List<Product> Items, int Total) ListProducts(int page, string? category)
    {
        lock (_lock)
        {
            ExpireDue();
            var all = _products.Values.Where(p => category is null || p.Category == category).ToList();
            return (all.Skip(Offset(page)).Take(5).Select(Copy).ToList(), all.Count);
        }
    }

    public Product GetProduct(string id)
    {
        lock (_lock)
        {
            ExpireDue();
            return Copy(Find(id));
        }
    }

    static int Offset(int page) => (int)Math.Min((page - 1L) * 5, int.MaxValue);

    static Product Copy(Product p) => new()
    {
        Id = p.Id, Name = p.Name, Description = p.Description, Category = p.Category,
        Price = p.Price, Discount = p.Discount, Stock = p.Stock
    };

    Product Find(string id) => _products.TryGetValue(id, out var p) ? p : throw ApiException.ProductNotFound();

    // ---------- Carrito ----------

    Dictionary<string, int> Cart(string customer) =>
        _carts.TryGetValue(customer, out var c) ? c : _carts[customer] = [];

    List<Line> Lines(string customer) => Cart(customer)
        .OrderBy(x => x.Key, ById)
        .Select(x => ToLine(_products[x.Key], x.Value))
        .ToList();

    static Line ToLine(Product p, int quantity) => new(p.Id, p.Name, quantity, p.Price, p.Discount);

    public List<Line> GetCart(string customer)
    {
        lock (_lock) return Lines(customer);
    }

    public Amounts GetSummary(string customer)
    {
        lock (_lock) return Amounts.Calculate(Lines(customer), rules);
    }

    public List<Line> AddItem(string customer, string key, string productId, decimal quantity)
    {
        lock (_lock)
        {
            ExpireDue();
            var fingerprint = $"{productId}|{quantity.ToString(CultureInfo.InvariantCulture)}";
            if (FindKey(customer, "cart", key) is { } used)
                return used.Fingerprint == fingerprint ? Lines(customer) : throw ApiException.KeyReused();

            var product = Find(productId);
            var cart = Cart(customer);
            if (quantity < 1) throw InvalidQuantity();
            cart[productId] = ValidQuantity(cart.GetValueOrDefault(productId) + quantity, product);
            SetKey(customer, "cart", key, fingerprint, null);
            _changedCarts.Add(customer);
            Persist();
            return Lines(customer);
        }
    }

    public List<Line> UpdateItem(string customer, string productId, decimal quantity)
    {
        lock (_lock)
        {
            ExpireDue();
            var cart = Cart(customer);
            if (!cart.ContainsKey(productId)) throw ApiException.ItemNotFound();
            cart[productId] = ValidQuantity(quantity, Find(productId));
            _changedCarts.Add(customer);
            Persist();
            return Lines(customer);
        }
    }

    public List<Line> RemoveItem(string customer, string productId)
    {
        lock (_lock)
        {
            if (!Cart(customer).Remove(productId)) throw ApiException.ItemNotFound();
            _changedCarts.Add(customer);
            Persist();
            return Lines(customer);
        }
    }

    static ApiException InvalidQuantity() => new(422, "INVALID_QUANTITY", "La cantidad debe ser mayor que cero.", "quantity");

    static int ValidQuantity(decimal quantity, Product product)
    {
        if (quantity < 1) throw InvalidQuantity();
        if (quantity > 5) throw new ApiException(422, "MAX_QUANTITY_EXCEEDED", "Puedes comprar hasta 5 unidades del mismo producto.", "quantity");
        if (quantity > product.Stock) throw new ApiException(422, "INSUFFICIENT_STOCK", "No hay stock suficiente.", "quantity");
        return (int)quantity;
    }

    // ---------- Pedidos ----------

    KeyEntry? FindKey(string customer, string operation, string key) =>
        _keys.TryGetValue((customer, operation, key), out var e) && Now - e.CreatedAt < TimeSpan.FromHours(24) ? e : null;

    public (Order Order, bool Created) CreateOrder(string customer, string key, OrderRequest request)
    {
        lock (_lock)
        {
            ExpireDue();

            // 1. Clave de idempotencia
            if (FindKey(customer, "order", key) is { } used)
                return used.Fingerprint == request.Fingerprint ? (_orders[used.OrderId!.Value], false) : throw ApiException.KeyReused();

            // 2. Un solo pedido pendiente
            if (_pending.TryGetValue(customer, out var pending))
                throw new ApiException(409, "PENDING_ORDER_EXISTS", "Ya tienes un pedido pendiente.", extra: new { orderId = pending.Id });

            // 3. Carrito
            var lines = Lines(customer);
            if (lines.Count == 0) throw new ApiException(422, "EMPTY_CART", "El carrito no contiene productos.");
            if (!request.Prices.Keys.ToHashSet().SetEquals(lines.Select(l => l.ProductId))) throw ApiException.Invalid("expectedPrices");
            var amounts = Amounts.Calculate(lines, rules);
            if (amounts.Subtotal < rules.MinimumSubtotal)
                throw new ApiException(422, "MINIMUM_NOT_REACHED", $"El importe mínimo de compra es S/ {rules.MinimumSubtotal.ToString("0.00", CultureInfo.InvariantCulture)}.");

            // 4. El cambio de precio se informa antes que la falta de stock
            if (lines.Any(l => request.Prices[l.ProductId] != l.UnitPrice) || request.Total != amounts.Total)
                throw new ApiException(409, "PRICE_CHANGED", "El importe del carrito cambió. Revísalo antes de confirmar.",
                    extra: new { items = lines.Select(Json.Line).ToList(), amounts = Json.Amounts(amounts) });
            if (lines.Any(l => l.Quantity > _products[l.ProductId].Stock))
                throw new ApiException(409, "INSUFFICIENT_STOCK", "No hay stock suficiente para uno o más productos.");

            return (Commit(customer, key, request, lines, amounts), true);
        }
    }

    /// <summary>Reserva el stock, guarda el pedido y vacía el carrito. Si algo falla, lo deshace todo.</summary>
    Order Commit(string customer, string key, OrderRequest request, List<Line> lines, Amounts amounts)
    {
        var stockBefore = lines.ToDictionary(l => l.ProductId, l => _products[l.ProductId].Stock);
        try
        {
            foreach (var l in lines) _products[l.ProductId].Stock -= l.Quantity;
            _changedProducts.UnionWith(stockBefore.Keys);
            if (_failAfterReserve) throw new InvalidOperationException("Fallo simulado de la base de datos");
            var order = Insert(customer, "PENDIENTE", Now, lines, amounts, request.Address);
            Cart(customer).Clear();
            _changedCarts.Add(customer);
            SetKey(customer, "order", key, request.Fingerprint, order.Id);
            Persist();
            return order;
        }
        catch
        {
            foreach (var (id, stock) in stockBefore) _products[id].Stock = stock;
            ForgetChanges();
            throw;
        }
    }

    Order Insert(string customer, string status, DateTimeOffset createdAt, List<Line> lines, Amounts amounts, Address address)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(), Sequence = ++_sequence, CreatedAt = createdAt, Customer = _customers[customer],
            Address = address, Lines = lines, Amounts = amounts, Status = status
        };
        Index(order);
        _changedOrders.Add(order);
        return order;
    }

    void Index(Order order)
    {
        var customer = order.Customer.Id;
        _orders[order.Id] = order;
        if (!_ordersByCustomer.TryGetValue(customer, out var list)) _ordersByCustomer[customer] = list = [];
        list.Add(order);
        if (order.Status == "PENDIENTE") _pending[customer] = order;
    }

    public (List<Order> Items, int Total) ListOrders(string customer, int page)
    {
        lock (_lock)
        {
            ExpireDue();
            var all = _ordersByCustomer.GetValueOrDefault(customer) ?? [];
            var items = all.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Sequence).Skip(Offset(page)).Take(5).ToList();
            return (items, all.Count);
        }
    }

    public Order GetOrder(string customer, Guid id)
    {
        lock (_lock)
        {
            ExpireDue();
            // Un pedido ajeno se responde igual que uno inexistente.
            return _orders.TryGetValue(id, out var o) && o.Customer.Id == customer ? o : throw ApiException.OrderNotFound();
        }
    }

    void Cancel(Order order)
    {
        foreach (var l in order.Lines) _products[l.ProductId].Stock += l.Quantity;
        order.Status = "CANCELADO";
        _pending.Remove(order.Customer.Id);
        _changedProducts.UnionWith(order.Lines.Select(l => l.ProductId));
        _changedOrders.Add(order);
    }

    /// <summary>Proceso de vencimiento. También se ejecuta antes de cada consulta, para no mostrar como pendiente un pedido vencido.</summary>
    public int ExpireDue()
    {
        lock (_lock)
        {
            var now = Now;
            var due = _pending.Values.Where(o => now >= o.Deadline).ToList();
            due.ForEach(Cancel);
            Persist();
            return due.Count;
        }
    }

    public bool CustomerExists(string id)
    {
        lock (_lock) return _customers.ContainsKey(id);
    }

    public List<Customer> Customers()
    {
        lock (_lock) return [.. _customers.Values];
    }

    public List<string> Categories()
    {
        lock (_lock) return _products.Values.Select(p => p.Category).Distinct().Order().ToList();
    }

    // ---------- Datos iniciales y pruebas ----------

    public void Reset(string csvPath, HashSet<string>? only, bool freeze)
    {
        lock (_lock)
        {
            Clear();
            _customers["A"] = new("A", "Ana Pérez");
            _customers["B"] = new("B", "Luis Rojas");
            _failAfterReserve = false;
            _frozen = freeze ? DateTimeOffset.UtcNow : null;
            foreach (var row in File.ReadAllLines(csvPath).Skip(1).Where(x => x.Length > 0))
            {
                var f = Regex.Matches(row, "\"((?:[^\"]|\"\")*)\"").Select(m => m.Groups[1].Value.Replace("\"\"", "\"")).ToArray();
                if (only is not null && !only.Contains(f[0])) continue;
                _products[f[0]] = new()
                {
                    Id = f[0], Name = f[1], Description = f[2], Category = f[5], Stock = int.Parse(f[6]),
                    Price = decimal.Parse(f[3], CultureInfo.InvariantCulture), Discount = decimal.Parse(f[8], CultureInfo.InvariantCulture)
                };
            }
            PersistAll();
        }
    }

    public void LoadVolume(int products, int customers)
    {
        lock (_lock)
        {
            _products.Clear();
            for (var i = 1; i <= products; i++)
                _products[$"P{i:0000}"] = new()
                {
                    Id = $"P{i:0000}", Name = $"Producto {i}", Description = $"Producto de carga {i}", Category = $"categoria-{i % 10}",
                    Price = 20m + i % 100, Discount = i % 5 == 0 ? 10 : 0, Stock = 1_000_000
                };
            for (var i = 1; i <= customers; i++) _customers[$"C{i}"] = new($"C{i}", $"Cliente {i}");
            PersistAll();
        }
    }

    public void SetProduct(string id, decimal? price, decimal? discount, int? stock)
    {
        lock (_lock)
        {
            var p = Find(id);
            p.Price = price ?? p.Price; p.Discount = discount ?? p.Discount; p.Stock = stock ?? p.Stock;
            _changedProducts.Add(id);
            Persist();
        }
    }

    public void SetClock(DateTimeOffset? at, double advanceSeconds)
    {
        lock (_lock) _frozen = (at ?? Now).AddSeconds(advanceSeconds);
    }

    public void SetFault(bool enabled)
    {
        lock (_lock) _failAfterReserve = enabled;
    }

    /// <summary>Prepara un pedido directamente en los datos. No modifica el stock.</summary>
    public Order Seed(string customer, string status, DateTimeOffset createdAt, Dictionary<string, int> items, Address address)
    {
        lock (_lock)
        {
            if (status == "PENDIENTE" && _pending.ContainsKey(customer)) throw ApiException.Invalid("status");
            var lines = items.Select(x => ToLine(Find(x.Key), x.Value)).ToList();
            var order = Insert(customer, status, createdAt, lines, Amounts.Calculate(lines, rules), address);
            Persist();
            return order;
        }
    }

    /// <summary>Simula el módulo de pagos: start, approve o reject.</summary>
    public Order Payment(Guid id, string action)
    {
        lock (_lock)
        {
            ExpireDue();
            if (!_orders.TryGetValue(id, out var o)) throw ApiException.OrderNotFound();
            if (o.Status != "PENDIENTE") throw ApiException.Invalid("status");
            switch (action)
            {
                case "start" when o.PaymentStartedAt is null:
                    o.PaymentStartedAt = Now;
                    break;
                case "approve":
                    o.Status = "CONFIRMADO";
                    _pending.Remove(o.Customer.Id);
                    break;
                case "reject" when o.PaymentStartedAt is not null:
                    o.PaymentStartedAt = null; // Vuelve a regir el plazo original
                    ExpireDue();
                    break;
                default: throw ApiException.Invalid("action");
            }
            _changedOrders.Add(o);
            Persist();
            return o;
        }
    }
}
