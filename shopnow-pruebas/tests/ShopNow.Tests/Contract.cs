using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ShopNow.Tests;

/// <summary>
/// Comprueba cada respuesta contra ShopNow - Contrato API.yaml v1.6.0:
/// códigos HTTP permitidos por operación, campos obligatorios, tipos, formatos y valores.
/// </summary>
public static class Contract
{
    static readonly string[] Codes =
    [
        "INVALID_PARAMETER", "UNAUTHORIZED", "PRODUCT_NOT_FOUND", "CART_ITEM_NOT_FOUND", "ORDER_NOT_FOUND", "INSUFFICIENT_STOCK",
        "PRICE_CHANGED", "INVALID_QUANTITY", "MAX_QUANTITY_EXCEEDED", "EMPTY_CART", "MINIMUM_NOT_REACHED", "IDEMPOTENCY_KEY_REUSED",
        "PENDING_ORDER_EXISTS", "INTERNAL_ERROR", "TIMEOUT"
    ];

    static readonly (string Method, string Path, int[] Status, Action<V> Shape)[] Operations =
    [
        ("GET", "^/products$", [200, 400, 500, 504], v => Page(v, Product)),
        ("GET", "^/products/[^/]+$", [200, 400, 404, 500, 504], v => { Product(v); Discount(v); }),
        ("GET", "^/cart$", [200, 401, 500, 504], Cart),
        ("POST", "^/cart/items$", [200, 400, 401, 404, 422, 500, 504], Cart),
        ("PATCH", "^/cart/items/[^/]+$", [200, 400, 401, 404, 422, 500, 504], Cart),
        ("DELETE", "^/cart/items/[^/]+$", [200, 400, 401, 404, 500, 504], Cart),
        ("GET", "^/cart/summary$", [200, 401, 500, 504], Amounts),
        ("POST", "^/orders$", [200, 201, 400, 401, 409, 422, 500, 504], Order),
        ("GET", "^/orders$", [200, 400, 401, 500, 504], v => Page(v, Order)),
        ("GET", "^/orders/[^/]+$", [200, 400, 401, 404, 500, 504], Order)
    ];

    public static List<string> Validate(string method, string path, Resp r)
    {
        var v = new V(r.Json, "respuesta", []);
        var clean = path.Split('?')[0];
        var op = Operations.FirstOrDefault(o => o.Method == method && Regex.IsMatch(clean, o.Path));
        if (op.Shape is null) return [$"Operación fuera del contrato: {method} {clean}"];
        if (!op.Status.Contains(r.Status)) v.Problems.Add($"HTTP {r.Status} no está definido para {method} {clean}");
        if (r.Json is null) v.Problems.Add("El cuerpo no es JSON");
        else if (r.Status < 300) op.Shape(v);
        else Error(v);
        return v.Problems;
    }

    static void Error(V v)
    {
        v.Enum("code", Codes);
        v.Text("message");
        if (v.Value("code") == "PRICE_CHANGED") { v.Each("items", Line); Amounts(v.At("amounts")); }
        if (v.Value("code") == "PENDING_ORDER_EXISTS") v.Match("orderId", Uuid);
    }

    const string Uuid = "^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$";
    const string Money = @"^[0-9]+\.[0-9]{2}$";
    const string ProductId = "^P[0-9]{1,8}$";
    const string DateTime = @"^\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d(\.\d+)?(Z|[+-]\d\d:\d\d)$";

    static void Page(V v, Action<V> item)
    {
        v.Each("items", item, max: 5);
        v.Int("page", 1); v.Int("pageSize", 5, 5); v.Int("totalItems", 0); v.Int("totalPages", 0);
    }

    static void Product(V v)
    {
        v.Match("id", ProductId); v.Text("name"); v.Text("description"); v.Match("price", Money); v.Enum("currency", "PEN");
        v.Text("category"); v.Int("stock", 0); v.Enum("availability", "DISPONIBLE", "AGOTADO");
    }

    static void Discount(V v)
    {
        if (v.Node is not JsonObject o || !o.ContainsKey("currentDiscount")) { v.Problems.Add("Falta currentDiscount"); return; }
        if (o["currentDiscount"] is { } d && !(d["percentage"]?.GetValueKind() == JsonValueKind.Number && (decimal)d["percentage"]! is > 0 and <= 100))
            v.Problems.Add("currentDiscount.percentage no es un número mayor que 0 y hasta 100");
    }

    static void Line(V v)
    {
        v.Match("productId", ProductId); v.Text("name"); v.Int("quantity", 1, 5); v.Match("unitPrice", Money); v.Match("subtotal", Money);
    }

    static void Cart(V v) { v.Each("items", Line); v.Enum("currency", "PEN"); }

    static void Amounts(V v)
    {
        foreach (var f in new[] { "subtotal", "discount", "igv", "shipping", "total" }) v.Match(f, Money);
        v.Enum("currency", "PEN");
    }

    static void Order(V v)
    {
        v.Match("id", Uuid); v.Match("createdAt", DateTime); v.Enum("status", "PENDIENTE", "CONFIRMADO", "CANCELADO");
        if (v.Value("status") == "PENDIENTE") v.Match("expiresAt", DateTime);
        else if (v.Value("expiresAt") is not null) v.Problems.Add("expiresAt debe ser null si el pedido no está PENDIENTE");
        v.At("customer").Text("id"); v.At("customer").Text("name");
        var a = v.At("shippingAddress");
        a.Text("addressLine"); a.Text("district"); a.Match("phone", "^9[0-9]{8}$");
        v.Each("items", Line, min: 1);
        Amounts(v.At("amounts"));
    }

    sealed record V(JsonNode? Node, string Path, List<string> Problems)
    {
        JsonNode? Get(string f) => (Node as JsonObject)?[f];
        public V At(string f) => new(Get(f), $"{Path}.{f}", Problems);
        public string? Value(string f) => Get(f)?.ToString();
        bool Is(string f, JsonValueKind kind) => Get(f)?.GetValueKind() == kind;

        public void Text(string f) { if (!Is(f, JsonValueKind.String)) Problems.Add($"{Path}.{f} no es un texto"); }
        public void Match(string f, string pattern) { if (!Is(f, JsonValueKind.String) || !Regex.IsMatch(Value(f)!, pattern)) Problems.Add($"{Path}.{f} tiene un formato inválido: {Value(f) ?? "null"}"); }
        public void Enum(string f, params string[] values) { if (!values.Contains(Value(f))) Problems.Add($"{Path}.{f} tiene un valor no permitido: {Value(f) ?? "null"}"); }
        public void Int(string f, int min, int max = int.MaxValue) { if (!Is(f, JsonValueKind.Number) || !int.TryParse(Value(f), out var n) || n < min || n > max) Problems.Add($"{Path}.{f} no es un entero válido: {Value(f) ?? "null"}"); }

        public void Each(string f, Action<V> check, int min = 0, int max = int.MaxValue)
        {
            if (Get(f) is not JsonArray a || a.Count < min || a.Count > max) { Problems.Add($"{Path}.{f} no es una lista válida"); return; }
            for (var i = 0; i < a.Count; i++) check(new(a[i], $"{Path}.{f}[{i}]", Problems));
        }
    }
}
