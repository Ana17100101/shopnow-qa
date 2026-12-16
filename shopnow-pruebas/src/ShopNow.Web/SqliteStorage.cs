using System.Globalization;
using Microsoft.Data.Sqlite;
using ShopNow.Api;

namespace ShopNow.Web;

/// <summary>
/// Guarda los datos en un archivo SQLite. Mantiene el archivo bloqueado mientras la tienda está abierta,
/// porque dos procesos con su propia copia en memoria podrían vender la misma unidad.
/// </summary>
public sealed class SqliteStorage : IStorage, IDisposable
{
    // La base de datos repite las reglas críticas: sin stock negativo, sin cantidades fuera de rango y un solo pedido pendiente por cliente.
    const string Schema = """
        CREATE TABLE IF NOT EXISTS customers (id TEXT PRIMARY KEY, name TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS products (
            id TEXT PRIMARY KEY, name TEXT NOT NULL, description TEXT NOT NULL, category TEXT NOT NULL,
            price TEXT NOT NULL, discount TEXT NOT NULL, stock INTEGER NOT NULL CHECK (stock >= 0));
        CREATE TABLE IF NOT EXISTS cart_items (
            customer_id TEXT NOT NULL REFERENCES customers(id), product_id TEXT NOT NULL REFERENCES products(id),
            quantity INTEGER NOT NULL CHECK (quantity BETWEEN 1 AND 5), PRIMARY KEY (customer_id, product_id));
        CREATE TABLE IF NOT EXISTS orders (
            id TEXT PRIMARY KEY, sequence INTEGER NOT NULL UNIQUE, customer_id TEXT NOT NULL REFERENCES customers(id),
            created_at TEXT NOT NULL, status TEXT NOT NULL CHECK (status IN ('PENDIENTE', 'CONFIRMADO', 'CANCELADO')), payment_started_at TEXT,
            address_line TEXT NOT NULL, district TEXT NOT NULL, phone TEXT NOT NULL,
            subtotal TEXT NOT NULL, discount TEXT NOT NULL, igv TEXT NOT NULL, shipping TEXT NOT NULL, total TEXT NOT NULL);
        CREATE UNIQUE INDEX IF NOT EXISTS one_pending_order ON orders (customer_id) WHERE status = 'PENDIENTE';
        CREATE TABLE IF NOT EXISTS order_items (
            order_id TEXT NOT NULL REFERENCES orders(id), position INTEGER NOT NULL, product_id TEXT NOT NULL, name TEXT NOT NULL,
            quantity INTEGER NOT NULL, unit_price TEXT NOT NULL, discount TEXT NOT NULL, PRIMARY KEY (order_id, position));
        CREATE TABLE IF NOT EXISTS idempotency_keys (
            customer_id TEXT NOT NULL, operation TEXT NOT NULL, key TEXT NOT NULL, fingerprint TEXT NOT NULL,
            order_id TEXT REFERENCES orders(id), created_at TEXT NOT NULL, PRIMARY KEY (customer_id, operation, key));
        """;

    readonly SqliteConnection _db;

    public SqliteStorage(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        _db = new(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false, DefaultTimeout = 2 }.ToString());
        _db.Open();
        Run("PRAGMA locking_mode = EXCLUSIVE; PRAGMA journal_mode = WAL; PRAGMA synchronous = FULL; PRAGMA foreign_keys = ON;");
        Run(Schema);
    }

    public Batch? Load()
    {
        var customers = Read("SELECT id, name FROM customers", r => new Customer(r.GetString(0), r.GetString(1)));
        if (customers.Count == 0) return null;
        var byId = customers.ToDictionary(c => c.Id);
        var products = Read("SELECT id, name, description, category, price, discount, stock FROM products", r => new Product
        {
            Id = r.GetString(0), Name = r.GetString(1), Description = r.GetString(2), Category = r.GetString(3),
            Price = Number(r, 4), Discount = Number(r, 5), Stock = r.GetInt32(6)
        });
        var carts = Read("SELECT customer_id, product_id, quantity FROM cart_items", r => (Customer: r.GetString(0), Product: r.GetString(1), Quantity: r.GetInt32(2)))
            .GroupBy(x => x.Customer).ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Product, x => x.Quantity));
        var lines = Read("SELECT order_id, product_id, name, quantity, unit_price, discount FROM order_items ORDER BY order_id, position",
            r => (Order: r.GetString(0), Line: new Line(r.GetString(1), r.GetString(2), r.GetInt32(3), Number(r, 4), Number(r, 5)))).ToLookup(x => x.Order, x => x.Line);
        var orders = Read("""
            SELECT id, sequence, customer_id, created_at, status, payment_started_at, address_line, district, phone, subtotal, discount, igv, shipping, total
            FROM orders
            """, r => new Order
        {
            Id = Guid.Parse(r.GetString(0)), Sequence = r.GetInt64(1), Customer = byId[r.GetString(2)], CreatedAt = Date(r, 3), Status = r.GetString(4),
            PaymentStartedAt = r.IsDBNull(5) ? null : Date(r, 5), Address = new(r.GetString(6), r.GetString(7), r.GetString(8)),
            Amounts = new(Number(r, 9), Number(r, 10), Number(r, 11), Number(r, 12), Number(r, 13)), Lines = lines[r.GetString(0)].ToList()
        });
        var keys = Read("SELECT customer_id, operation, key, fingerprint, order_id, created_at FROM idempotency_keys",
            r => new KeyRecord(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.IsDBNull(4) ? null : Guid.Parse(r.GetString(4)), Date(r, 5)));
        return new(customers, products, carts, orders, keys);
    }

    public void Save(Batch b)
    {
        using var t = _db.BeginTransaction();
        if (b.ReplaceAll)
            Run("DELETE FROM idempotency_keys; DELETE FROM order_items; DELETE FROM orders; DELETE FROM cart_items; DELETE FROM products; DELETE FROM customers;");
        foreach (var c in b.Customers) Run("INSERT INTO customers VALUES ($1, $2)", c.Id, c.Name);
        foreach (var p in b.Products)
            Run("""
                INSERT INTO products VALUES ($1, $2, $3, $4, $5, $6, $7)
                ON CONFLICT (id) DO UPDATE SET price = excluded.price, discount = excluded.discount, stock = excluded.stock
                """, p.Id, p.Name, p.Description, p.Category, p.Price, p.Discount, p.Stock);
        foreach (var (customer, items) in b.Carts)
        {
            Run("DELETE FROM cart_items WHERE customer_id = $1", customer);
            foreach (var (product, quantity) in items) Run("INSERT INTO cart_items VALUES ($1, $2, $3)", customer, product, quantity);
        }
        foreach (var o in b.Orders)
        {
            // De un pedido ya guardado solo cambian el estado y el pago
            if (Run("UPDATE orders SET status = $2, payment_started_at = $3 WHERE id = $1", o.Id, o.Status, o.PaymentStartedAt) > 0) continue;
            Run("INSERT INTO orders VALUES ($1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14)",
                o.Id, o.Sequence, o.Customer.Id, o.CreatedAt, o.Status, o.PaymentStartedAt, o.Address.AddressLine, o.Address.District, o.Address.Phone,
                o.Amounts.Subtotal, o.Amounts.Discount, o.Amounts.Igv, o.Amounts.Shipping, o.Amounts.Total);
            for (var i = 0; i < o.Lines.Count; i++)
                Run("INSERT INTO order_items VALUES ($1, $2, $3, $4, $5, $6, $7)",
                    o.Id, i, o.Lines[i].ProductId, o.Lines[i].Name, o.Lines[i].Quantity, o.Lines[i].UnitPrice, o.Lines[i].Discount);
        }
        foreach (var k in b.Keys)
            Run("INSERT OR REPLACE INTO idempotency_keys VALUES ($1, $2, $3, $4, $5, $6)", k.Customer, k.Operation, k.Key, k.Fingerprint, k.OrderId, k.CreatedAt);
        t.Commit();
    }

    /// <summary>Ejecuta una instrucción. Los importes se guardan como texto para no perder exactitud.</summary>
    public int Run(string sql, params object?[] values)
    {
        using var c = _db.CreateCommand();
        c.CommandText = sql;
        for (var i = 0; i < values.Length; i++)
            c.Parameters.AddWithValue($"${i + 1}", values[i] switch
            {
                null => DBNull.Value,
                decimal d => d.ToString(CultureInfo.InvariantCulture),
                Guid g => g.ToString(),
                DateTimeOffset d => d.ToString("O", CultureInfo.InvariantCulture),
                var v => v
            });
        return c.ExecuteNonQuery();
    }

    List<T> Read<T>(string sql, Func<SqliteDataReader, T> map)
    {
        using var c = _db.CreateCommand();
        c.CommandText = sql;
        using var r = c.ExecuteReader();
        var list = new List<T>();
        while (r.Read()) list.Add(map(r));
        return list;
    }

    static decimal Number(SqliteDataReader r, int i) => decimal.Parse(r.GetString(i), CultureInfo.InvariantCulture);
    static DateTimeOffset Date(SqliteDataReader r, int i) => DateTimeOffset.Parse(r.GetString(i), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    public void Dispose() => _db.Dispose();
}
