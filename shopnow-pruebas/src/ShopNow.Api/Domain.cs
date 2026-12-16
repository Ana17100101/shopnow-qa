namespace ShopNow.Api;

/// <summary>Reglas de importe. Son configurables porque Contabilidad y Legal aún deben confirmarlas.</summary>
public sealed class Rules
{
    public decimal IgvRate { get; set; } = 0.18m;
    public bool ShippingIncludesIgv { get; set; }
    public decimal ShippingCost { get; set; } = 12m;
    public decimal FreeShippingFrom { get; set; } = 200m;
    public decimal MaxDiscountRate { get; set; } = 0.30m;
    public decimal MinimumSubtotal { get; set; } = 20m;
}

public sealed class Product
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Category { get; init; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public int Stock { get; set; }
}

public sealed record Line(string ProductId, string Name, int Quantity, decimal UnitPrice, decimal Discount)
{
    public decimal Subtotal => UnitPrice * Quantity;
}

public sealed record Amounts(decimal Subtotal, decimal Discount, decimal Igv, decimal Shipping, decimal Total)
{
    static decimal Round(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

    public static Amounts Calculate(IReadOnlyCollection<Line> lines, Rules r)
    {
        if (lines.Count == 0) return new(0, 0, 0, 0, 0);
        var subtotal = lines.Sum(l => l.Subtotal);
        var raw = lines.Sum(l => l.Subtotal * l.Discount / 100m);
        // El tope se aplica antes de redondear; el envío se evalúa con el descuento ya redondeado.
        var discount = Round(Math.Min(raw, subtotal * r.MaxDiscountRate));
        var net = subtotal - discount;
        var shipping = net >= r.FreeShippingFrom ? 0m : r.ShippingCost;
        var igv = Round((net + (r.ShippingIncludesIgv ? shipping : 0m)) * r.IgvRate);
        return new(subtotal, discount, igv, shipping, net + igv + shipping);
    }
}

public sealed record Address(string AddressLine, string District, string Phone);
public sealed record Customer(string Id, string Name);

public sealed class Order
{
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(30);

    public required Guid Id { get; init; }
    public required long Sequence { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required Customer Customer { get; init; }
    public required Address Address { get; init; }
    public required IReadOnlyList<Line> Lines { get; init; }
    public required Amounts Amounts { get; init; }
    public string Status { get; set; } = "PENDIENTE";
    public DateTimeOffset? PaymentStartedAt { get; set; }

    /// <summary>30 minutos desde la creación o, si el pago se inició a tiempo, desde el inicio del pago.</summary>
    public DateTimeOffset Deadline => (PaymentStartedAt ?? CreatedAt) + Window;
}

public sealed class ApiException(int status, string code, string message, string? field = null, object? extra = null) : Exception(message)
{
    public int Status { get; } = status;
    public string Code { get; } = code;
    public string? Field { get; } = field;
    public object? Extra { get; } = extra;

    public static ApiException Invalid(string field) => new(400, "INVALID_PARAMETER", "El valor enviado no tiene un formato válido.", field);
    public static ApiException ProductNotFound() => new(404, "PRODUCT_NOT_FOUND", "El producto no fue encontrado.");
    public static ApiException ItemNotFound() => new(404, "CART_ITEM_NOT_FOUND", "El producto no está en el carrito.");
    public static ApiException OrderNotFound() => new(404, "ORDER_NOT_FOUND", "El pedido no fue encontrado.");
    public static ApiException Unauthorized() => new(401, "UNAUTHORIZED", "Debes iniciar sesión para continuar.");
    public static ApiException KeyReused() => new(409, "IDEMPOTENCY_KEY_REUSED", "Esta solicitud ya se usó con otros datos. Genera una nueva.");
}
