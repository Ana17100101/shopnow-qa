using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;
using ShopNow.Api;
using ShopNow.Web;

// Comprueba lo que la tienda añade a la API: datos permanentes, fallos de la base de datos y pago simulado.
Console.OutputEncoding = System.Text.Encoding.UTF8;
var folder = Directory.CreateTempSubdirectory("shopnow-");
var csv = Path.Combine(AppContext.BaseDirectory, "catalogo.csv");
var address = new Address("Av. Prueba 123", "Lima", "900000001");
var failed = 0;

void Check(string name, object? expected, object? actual)
{
    var ok = Equals(expected, actual);
    if (!ok) failed++;
    Console.WriteLine(ok ? $"PASSED {name}" : $"FAILED {name}: esperado {expected}; obtenido {actual}");
}
string Db(string name) => Path.Combine(folder.FullName, name + ".db");
Store Open(SqliteStorage storage)
{
    var s = new Store(new Rules(), storage);
    if (!s.Restore()) s.Reset(csv, null, false);
    return s;
}
OrderRequest Request(string product, decimal price, decimal total) => new(new() { [product] = price }, total, address);
string Throws<T>(Action a) where T : Exception { try { a(); return "sin error"; } catch (T) { return "error"; } }

// 1. Los datos siguen ahí después de cerrar y abrir
Guid id;
using (var storage = new SqliteStorage(Db("reinicio")))
{
    var s = Open(storage);
    s.AddItem("A", "k1", "P01", 2);
    id = s.CreateOrder("A", "k2", Request("P01", 100m, 236m)).Order.Id;
    s.Payment(id, "start");
    s.AddItem("A", "k3", "P17", 3);
    s.AddItem("B", "k1", "P03", 1);
}
using (var storage = new SqliteStorage(Db("reinicio")))
{
    var s = Open(storage);
    var o = s.GetOrder("A", id);
    Check("Reinicio: el pedido conserva estado, total y dirección", ("PENDIENTE", 236m, address), (o.Status, o.Amounts.Total, o.Address));
    Check("Reinicio: el pago iniciado se conserva", true, o.PaymentStartedAt is not null);
    Check("Reinicio: el stock sigue reservado", 8, s.GetProduct("P01").Stock);
    Check("Reinicio: cada cliente conserva su carrito", ("P17×3", "P03×1"), (string.Join(",", s.GetCart("A").Select(l => $"{l.ProductId}×{l.Quantity}")), string.Join(",", s.GetCart("B").Select(l => $"{l.ProductId}×{l.Quantity}"))));
    var (again, created) = s.CreateOrder("A", "k2", Request("P01", 100m, 236m));
    Check("Reinicio: un reintento recupera el pedido original", (id, false), (again.Id, created));
    Check("Reinicio: sigue habiendo un solo pedido pendiente", "error", Throws<ApiException>(() => s.CreateOrder("A", "k4", Request("P17", 10.05m, 40m))));
    s.SetClock(DateTimeOffset.UtcNow.AddMinutes(31), 0);
    Check("Reinicio: el pedido vence y devuelve el stock", ("CANCELADO", 10), (s.GetOrder("A", id).Status, s.GetProduct("P01").Stock));
}
using (var storage = new SqliteStorage(Db("reinicio")))
{
    var s = Open(storage);
    Check("Reinicio: la cancelación quedó guardada", ("CANCELADO", 10), (s.GetOrder("A", id).Status, s.GetProduct("P01").Stock));
}

// 2. La base de datos falla a mitad de la transacción
using (var storage = new SqliteStorage(Db("fallo")))
{
    var s = Open(storage);
    s.AddItem("A", "k1", "P01", 2);
    storage.Run("CREATE TRIGGER falla BEFORE INSERT ON order_items BEGIN SELECT RAISE(ABORT, 'fallo provocado'); END");
    Check("Fallo: generar el pedido devuelve un error", "error", Throws<SqliteException>(() => s.CreateOrder("A", "k2", Request("P01", 100m, 236m))));
    Check("Fallo: no hay pedido, el stock no cambia y el carrito se conserva", (0, 10, 2), (s.ListOrders("A", 1).Total, s.GetProduct("P01").Stock, s.GetCart("A").Single().Quantity));
    var saved = storage.Load()!;
    Check("Fallo: la base de datos tampoco cambió", (0, 10, 2), (saved.Orders.Count, saved.Products.Single(p => p.Id == "P01").Stock, saved.Carts["A"]["P01"]));
    storage.Run("DROP TRIGGER falla");
    Check("Fallo: la misma clave sirve al recuperarse", true, s.CreateOrder("A", "k2", Request("P01", 100m, 236m)).Created);

    storage.Run("CREATE TRIGGER falla BEFORE INSERT ON cart_items BEGIN SELECT RAISE(ABORT, 'fallo provocado'); END");
    Check("Fallo: agregar al carrito devuelve un error", "error", Throws<SqliteException>(() => s.AddItem("B", "k9", "P03", 1)));
    Check("Fallo: el carrito no muestra lo que no se guardó", 0, s.GetCart("B").Count);
}

// 3. Pago simulado y acceso, por HTTP
using (var storage = new SqliteStorage(Db("http")))
{
    await using var app = ApiHost.Build(["--urls", "http://127.0.0.1:0"], _ => storage, Shop.Map);
    await app.StartAsync();
    using var http = new HttpClient { BaseAddress = new(app.Urls.First()) };

    async Task<(int Status, JsonNode? Body)> Send(string method, string path, object? body = null, string? token = null)
    {
        var m = new HttpRequestMessage(new(method), path) { Content = body is null ? null : JsonContent.Create(body) };
        if (token is not null) m.Headers.Authorization = new("Bearer", token);
        m.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        using var r = await http.SendAsync(m);
        var text = await r.Content.ReadAsStringAsync();
        return ((int)r.StatusCode, text.StartsWith('{') ? JsonNode.Parse(text) : null);
    }
    async Task<string> Login(string c) => (await Send("POST", "/demo/session", new { customer = c })).Body!["token"]!.ToString();
    async Task<string> NewOrder(string token)
    {
        await Send("POST", "/v1/cart/items", new { productId = "P01", quantity = 1 }, token);
        var r = await Send("POST", "/v1/orders", new { expectedPrices = new[] { new { productId = "P01", unitPrice = "100.00" } }, expectedTotal = "130.00", shippingAddress = new { addressLine = "Av. Prueba 123", district = "Lima", phone = "900000001" } }, token);
        return r.Body!["id"]!.ToString();
    }

    Check("Acceso: un cliente desconocido no entra", 401, (await Send("POST", "/demo/session", new { customer = "Z" })).Status);
    var a = await Login("A"); var b = await Login("B");
    var order = await NewOrder(a);
    var pay = $"/demo/orders/{order}/payment";
    Check("Pago: sin credencial se rechaza", 401, (await Send("POST", pay, new { action = "start" })).Status);
    Check("Pago: otro cliente no ve ni paga el pedido", (404, 404), ((await Send("GET", pay, null, b)).Status, (await Send("POST", pay, new { action = "start" }, b)).Status));
    Check("Pago: no se aprueba sin iniciarlo", 400, (await Send("POST", pay, new { action = "approve" }, a)).Status);
    await Send("POST", pay, new { action = "start" }, a);
    var rejected = await Send("POST", pay, new { action = "reject" }, a);
    Check("Pago: tras un rechazo a tiempo el pedido sigue pendiente", ("PENDIENTE", "false"), (rejected.Body!["status"]!.ToString(), rejected.Body["started"]!.ToString()));
    await Send("POST", pay, new { action = "start" }, a);
    Check("Pago: iniciar dos veces no da error", 200, (await Send("POST", pay, new { action = "start" }, a)).Status);
    await Send("POST", pay, new { action = "approve" }, a);
    Check("Pago: aprobado confirma el pedido", "CONFIRMADO", (await Send("GET", $"/v1/orders/{order}", null, a)).Body!["status"]!.ToString());
    Check("Pago: rechazar después no cambia el pedido", "CONFIRMADO", (await Send("POST", pay, new { action = "reject" }, a)).Body!["status"]!.ToString());
    Check("Controles de prueba: están desactivados", 404, (await Send("POST", "/__test/reset", new { })).Status);
    Check("Páginas: la tienda se sirve en la raíz", 200, (await Send("GET", "/")).Status);
    await app.StopAsync();
}

folder.Delete(true);
Console.WriteLine(failed == 0 ? "Todo correcto" : $"{failed} comprobaciones fallaron");
return failed == 0 ? 0 : 1;
