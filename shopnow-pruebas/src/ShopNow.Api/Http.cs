using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ShopNow.Api;

/// <summary>Da a cada respuesta la forma definida en el contrato.</summary>
public static class Json
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    static readonly TimeSpan Peru = TimeSpan.FromHours(-5);
    static string Money(decimal v) => v.ToString("0.00", CultureInfo.InvariantCulture);
    static string Date(DateTimeOffset d) => d.ToOffset(Peru).ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", CultureInfo.InvariantCulture);

    static Dictionary<string, object?> ProductFields(Product p) => new()
    {
        ["id"] = p.Id, ["name"] = p.Name, ["description"] = p.Description, ["price"] = Money(p.Price), ["currency"] = "PEN",
        ["category"] = p.Category, ["stock"] = p.Stock, ["availability"] = p.Stock > 0 ? "DISPONIBLE" : "AGOTADO"
    };

    public static object Product(Product p) => ProductFields(p);

    public static object ProductDetail(Product p)
    {
        var f = ProductFields(p);
        f["currentDiscount"] = p.Discount > 0 ? new { percentage = p.Discount } : null;
        return f;
    }

    public static object Line(Line l) => new
    {
        productId = l.ProductId, name = l.Name, quantity = l.Quantity, unitPrice = Money(l.UnitPrice), subtotal = Money(l.Subtotal)
    };

    public static object Cart(List<Line> lines) => new { items = lines.Select(Line), currency = "PEN" };

    public static object Amounts(Amounts a) => new
    {
        subtotal = Money(a.Subtotal), discount = Money(a.Discount), igv = Money(a.Igv), shipping = Money(a.Shipping), total = Money(a.Total), currency = "PEN"
    };

    public static object Order(Order o) => new
    {
        id = o.Id,
        createdAt = Date(o.CreatedAt),
        status = o.Status,
        expiresAt = o.Status == "PENDIENTE" ? Date(o.CreatedAt + ShopNow.Api.Order.Window) : null,
        customer = new { id = o.Customer.Id, name = o.Customer.Name },
        shippingAddress = new { addressLine = o.Address.AddressLine, district = o.Address.District, phone = o.Address.Phone },
        items = o.Lines.Select(Line),
        amounts = Amounts(o.Amounts)
    };

    public static object Page<T>(IEnumerable<T> items, int page, int total, Func<T, object> map) =>
        new { items = items.Select(map), page, pageSize = 5, totalItems = total, totalPages = (total + 4) / 5 };
}

/// <summary>Credencial firmada (HMAC) de uso exclusivo en pruebas.</summary>
public sealed class Tokens
{
    readonly byte[] _secret = RandomNumberGenerator.GetBytes(32);

    static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    string Sign(string payload) => B64(HMACSHA256.HashData(_secret, Encoding.UTF8.GetBytes(payload)));

    public string Issue(string customer, TimeSpan life)
    {
        var payload = B64(Encoding.UTF8.GetBytes($"{customer}|{DateTimeOffset.UtcNow.Add(life).ToUnixTimeSeconds()}"));
        return $"{payload}.{Sign(payload)}";
    }

    public string? Validate(string? header)
    {
        if (header is null || !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return null;
        var parts = header[7..].Trim().Split('.');
        if (parts.Length != 2) return null;
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Sign(parts[0])), Encoding.UTF8.GetBytes(parts[1]))) return null;
        var b = parts[0].Replace('-', '+').Replace('_', '/');
        var data = Encoding.UTF8.GetString(Convert.FromBase64String(b.PadRight((b.Length + 3) / 4 * 4, '='))).Split('|');
        return long.Parse(data[1]) > DateTimeOffset.UtcNow.ToUnixTimeSeconds() ? data[0] : null;
    }
}

/// <summary>Valida el formato de las solicitudes. Todo incumplimiento es un 400 INVALID_PARAMETER.</summary>
public static partial class Parse
{
    [GeneratedRegex(@"\AP[0-9]{1,8}\z")] private static partial Regex ProductIdPattern();
    [GeneratedRegex(@"\A[0-9]+\.[0-9]{2}\z")] private static partial Regex MoneyPattern();
    [GeneratedRegex(@"\A9[0-9]{8}\z")] private static partial Regex PhonePattern();
    [GeneratedRegex(@"\A-?[0-9]{1,20}\z")] private static partial Regex IntegerPattern();

    static readonly HashSet<string> Districts =
    [
        "Ancón", "Ate", "Barranco", "Breña", "Carabayllo", "Chaclacayo", "Chorrillos", "Cieneguilla", "Comas", "El Agustino",
        "Independencia", "Jesús María", "La Molina", "La Victoria", "Lima", "Lince", "Los Olivos", "Lurigancho", "Lurín",
        "Magdalena del Mar", "Miraflores", "Pachacámac", "Pucusana", "Pueblo Libre", "Puente Piedra", "Punta Hermosa",
        "Punta Negra", "Rímac", "San Bartolo", "San Borja", "San Isidro", "San Juan de Lurigancho", "San Juan de Miraflores",
        "San Luis", "San Martín de Porres", "San Miguel", "Santa Anita", "Santa María del Mar", "Santa Rosa", "Santiago de Surco",
        "Surquillo", "Villa El Salvador", "Villa María del Triunfo",
        "Bellavista", "Callao", "Carmen de la Legua Reynoso", "La Perla", "La Punta", "Mi Perú", "Ventanilla"
    ];

    public static IEnumerable<string> DistrictList => Districts;

    public static int Page(HttpRequest r)
    {
        if (!r.Query.TryGetValue("page", out var v)) return 1;
        return int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var p) && p >= 1 ? p : throw ApiException.Invalid("page");
    }

    public static string? Category(HttpRequest r)
    {
        if (!r.Query.TryGetValue("category", out var v)) return null;
        var s = v.ToString();
        return s.Length is >= 1 and <= 50 ? s : throw ApiException.Invalid("category");
    }

    public static string ProductId(string? s) => s is not null && ProductIdPattern().IsMatch(s) ? s : throw ApiException.Invalid("productId");

    public static string Key(HttpRequest r)
    {
        var k = r.Headers["Idempotency-Key"].ToString();
        return k.Length is >= 1 and <= 64 ? k : throw ApiException.Invalid("Idempotency-Key");
    }

    public static async Task<JsonElement> Body(HttpRequest r, params string[] fields)
    {
        try
        {
            using var doc = await JsonDocument.ParseAsync(r.Body);
            return Object(doc.RootElement.Clone(), "body", fields);
        }
        catch (JsonException) { throw ApiException.Invalid("body"); }
    }

    /// <summary>Exige exactamente los campos indicados, como pide additionalProperties: false.</summary>
    static JsonElement Object(JsonElement e, string name, params string[] fields)
    {
        if (e.ValueKind != JsonValueKind.Object) throw ApiException.Invalid(name);
        foreach (var p in e.EnumerateObject()) if (!fields.Contains(p.Name)) throw ApiException.Invalid(p.Name);
        foreach (var f in fields) if (!e.TryGetProperty(f, out _)) throw ApiException.Invalid(f);
        return e;
    }

    static string Text(JsonElement e, string field) =>
        e.GetProperty(field) is { ValueKind: JsonValueKind.String } v ? v.GetString()! : throw ApiException.Invalid(field);

    static decimal Money(JsonElement e, string field)
    {
        var s = Text(e, field);
        return MoneyPattern().IsMatch(s) && decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var d)
            ? d : throw ApiException.Invalid(field);
    }

    public static string ProductId(JsonElement e) => ProductId(Text(e, "productId"));

    /// <summary>Un entero fuera de rango llega a la regla de negocio (422); un valor no entero es un 400.</summary>
    public static decimal Quantity(JsonElement e)
    {
        var q = e.GetProperty("quantity");
        return q.ValueKind == JsonValueKind.Number && IntegerPattern().IsMatch(q.GetRawText())
            ? decimal.Parse(q.GetRawText(), CultureInfo.InvariantCulture) : throw ApiException.Invalid("quantity");
    }

    public static OrderRequest Order(JsonElement e)
    {
        var list = e.GetProperty("expectedPrices");
        if (list.ValueKind != JsonValueKind.Array) throw ApiException.Invalid("expectedPrices");
        var prices = new SortedDictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var item in list.EnumerateArray())
        {
            Object(item, "expectedPrices", "productId", "unitPrice");
            if (!prices.TryAdd(ProductId(item), Money(item, "unitPrice"))) throw ApiException.Invalid("expectedPrices");
        }
        var total = Money(e, "expectedTotal");
        var a = Object(e.GetProperty("shippingAddress"), "shippingAddress", "addressLine", "district", "phone");
        var line = Text(a, "addressLine");
        // JSON Schema cuenta caracteres Unicode, no unidades UTF-16: un emoji cuenta como 1.
        if (string.IsNullOrWhiteSpace(line) || line.EnumerateRunes().Count() > 150) throw ApiException.Invalid("addressLine");
        var district = Text(a, "district");
        if (!Districts.Contains(district)) throw ApiException.Invalid("district");
        var phone = Text(a, "phone");
        if (!PhonePattern().IsMatch(phone)) throw ApiException.Invalid("phone");
        return new(prices, total, new(line, district, phone));
    }
}
