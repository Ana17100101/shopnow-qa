using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ShopNow.Tests;

/// <summary>El ambiente no permite preparar o ejecutar el caso. Se informa como BLOCKED, nunca como PASSED.</summary>
public sealed class BlockedException(string message) : Exception(message);

public sealed record Check(string Description, string Expected, string Actual, bool Ok);

public sealed record Exchange(int Step, string Time, string Kind, string Method, string Url, Dictionary<string, string> Headers,
    JsonNode? RequestBody, int Status, JsonNode? ResponseBody, double Ms);

public sealed class Resp(int status, string raw)
{
    public int Status { get; } = status;
    public string Raw { get; } = raw;
    public JsonNode? Json { get; } = TryParse(raw);

    static JsonNode? TryParse(string s)
    {
        try { return JsonNode.Parse(s); } catch (JsonException) { return null; }
    }

    /// <summary>Lee un campo con una ruta como "amounts.total" o "items.0.productId".</summary>
    public string? this[string path] => Node(path) is { } n ? n is JsonValue ? n.ToString() : n.ToJsonString(Util.Json) : null;

    public JsonNode? Node(string path)
    {
        var n = Json;
        foreach (var part in path.Split('.'))
            n = n switch
            {
                JsonArray a when int.TryParse(part, out var i) && i < a.Count => a[i],
                JsonObject o => o[part],
                _ => null
            };
        return n;
    }

    public bool Has(string path) => path.Contains('.') ? Node(path) is not null : Json is JsonObject o && o.ContainsKey(path);
    public List<JsonNode> Items => (Node("items") as JsonArray)?.Select(x => x!).ToList() ?? [];
    public string Ids(string field = "id") => string.Join(", ", Items.Select(i => i[field]?.ToString()));
    /// <summary>Contenido del carrito o del pedido, por ejemplo "P01×2, P03×1".</summary>
    public string Lines => string.Join(", ", Items.Select(i => $"{i["productId"]}×{i["quantity"]}"));
}

public static class Util
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    public static readonly JsonSerializerOptions Pretty = new(Json) { WriteIndented = true };
}

/// <summary>Inicia la API en un proceso aparte, en un puerto libre de este equipo.</summary>
public sealed class ApiProcess : IDisposable
{
    readonly Process _process;
    readonly StringBuilder _log = new();
    public string Url { get; }
    public string Log { get { lock (_log) return _log.ToString(); } }

    ApiProcess(Process p, string url) { _process = p; Url = url; }

    public static async Task<ApiProcess> Start()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var url = $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}";
        listener.Stop();

        var configuration = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd('\\', '/')).Name;
        var dll = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "ShopNow.Api", configuration, "ShopNow.Api.dll"));
        var info = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (var a in new[] { dll, "--urls", url, "--TestControls", "true" }) info.ArgumentList.Add(a);
        var api = new ApiProcess(Process.Start(info)!, url);
        DataReceivedEventHandler save = (_, e) => { if (e.Data is not null) lock (api._log) api._log.AppendLine(e.Data); };
        api._process.OutputDataReceived += save;
        api._process.ErrorDataReceived += save;
        api._process.BeginOutputReadLine();
        api._process.BeginErrorReadLine();

        using var http = new HttpClient();
        for (var i = 0; i < 100; i++)
        {
            try { if ((await http.GetAsync($"{url}/v1/products")).IsSuccessStatusCode) return api; }
            catch (HttpRequestException) { }
            await Task.Delay(100);
        }
        api.Dispose();
        throw new InvalidOperationException("La API no inició: " + api.Log);
    }

    public void Dispose()
    {
        if (!_process.HasExited) _process.Kill(true);
        _process.Dispose();
    }
}

/// <summary>Contexto de un caso: envía solicitudes, guarda la evidencia y registra las comprobaciones.</summary>
public sealed class Ctx(HttpClient http, string baseUrl)
{
    readonly object _lock = new();
    readonly Dictionary<string, string> _tokens = [];
    int _step;
    public List<Exchange> Exchanges { get; } = [];
    public List<Check> Checks { get; } = [];
    public List<string> Log { get; } = [];

    void Write(string s) { lock (_lock) Log.Add($"{DateTime.Now:HH:mm:ss.fff} {s}"); }

    // ---------- HTTP ----------

    public async Task<string> Token(string customer, double minutes = 120)
    {
        if (minutes == 120 && _tokens.TryGetValue(customer, out var t)) return t;
        t = Environment.GetEnvironmentVariable($"SHOPNOW_TOKEN_{customer}") ?? (await Control("token", new { customer, minutes }))["token"]!;
        if (minutes == 120) _tokens[customer] = t;
        return t;
    }

    /// <param name="user">Cliente A o B; null envía la solicitud sin credencial.</param>
    public async Task<Resp> Send(string method, string path, object? body = null, string? user = "A", string? key = null,
        string? token = null, string? language = null)
    {
        var request = new HttpRequestMessage(new(method), $"{baseUrl}/v1{path}");
        var shown = new Dictionary<string, string>();
        if (token is not null || user is not null)
        {
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + (token ?? await Token(user!)));
            shown["Authorization"] = token is null ? $"Bearer *** (cliente {user})" : "Bearer *** (token del caso)";
        }
        if (key is not null) { request.Headers.TryAddWithoutValidation("Idempotency-Key", key); shown["Idempotency-Key"] = key; }
        if (language is not null) { request.Headers.TryAddWithoutValidation("Accept-Language", language); shown["Accept-Language"] = language; }
        var r = await Exchange(request, "contrato", method, "/v1" + path, shown, body);
        foreach (var problem in Contract.Validate(method, path, r))
            Add(new($"Contrato: {method} {path}", "Respuesta conforme al contrato v1.6.0", problem, false));
        return r;
    }

    /// <summary>Operación de preparación del ambiente. No forma parte del contrato.</summary>
    public async Task<Resp> Control(string path, object? body = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/__test/{path}");
        var r = await Exchange(request, "preparación", "POST", "/__test/" + path, [], body ?? new { }, hideResponse: path == "token");
        return r.Status is >= 200 and < 300 ? r : throw new BlockedException($"El ambiente no permite preparar el caso: /__test/{path} devolvió {r.Status}");
    }

    async Task<Resp> Exchange(HttpRequestMessage request, string kind, string method, string url, Dictionary<string, string> headers, object? body, bool hideResponse = false)
    {
        var json = body is null ? null : body as string ?? JsonSerializer.Serialize(body, Util.Json);
        if (json is not null) request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        var time = DateTime.Now;
        var watch = Stopwatch.StartNew();
        Resp r;
        try
        {
            using var response = await http.SendAsync(request);
            r = new((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        }
        catch (HttpRequestException e) { throw new BlockedException("Sin conexión con la API: " + e.Message); }
        var ms = Math.Round(watch.Elapsed.TotalMilliseconds, 1);
        lock (_lock)
        {
            var shown = hideResponse ? JsonNode.Parse("{\"token\":\"***\"}") : r.Json?.DeepClone();
            Exchanges.Add(new(++_step, time.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz"), kind, method, url, headers, json is null ? null : new Resp(0, json).Json, r.Status, shown, ms));
            Log.Add($"{time:HH:mm:ss.fff} [{kind}] {method} {url} -> {r.Status} {r["code"]} ({ms} ms)");
        }
        return r;
    }

    /// <summary>Envía la solicitud y corta la conexión sin leer la respuesta.</summary>
    public async Task SendAndDrop(string path, object body, string key)
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(body, Util.Json);
        var uri = new Uri(baseUrl);
        var head = $"POST /v1{path} HTTP/1.1\r\nHost: {uri.Authority}\r\nAuthorization: Bearer {await Token("A")}\r\nIdempotency-Key: {key}\r\nContent-Type: application/json\r\nContent-Length: {json.Length}\r\n\r\n";
        using (var tcp = new TcpClient())
        {
            await tcp.ConnectAsync(uri.Host, uri.Port);
            await tcp.GetStream().WriteAsync((byte[])[.. Encoding.ASCII.GetBytes(head), .. json]);
            // Espera a que la API responda, para cortar después de que procesó la solicitud.
            for (var i = 0; tcp.Available == 0; i++)
            {
                if (i == 500) throw new BlockedException("La API no respondió antes de cortar la conexión");
                await Task.Delay(10);
            }
            tcp.Client.LingerState = new(true, 0);
        }
        Write($"[contrato] POST /v1{path} con clave {key} -> conexión cortada sin leer la respuesta");
    }

    // ---------- Comprobaciones ----------

    void Add(Check c)
    {
        lock (_lock) Checks.Add(c);
        Write($"[{(c.Ok ? "OK" : "FALLA")}] {c.Description}: esperado {c.Expected}; obtenido {c.Actual}");
    }

    public void Eq(string description, object? expected, object? actual)
    {
        string e = expected?.ToString() ?? "null", a = actual?.ToString() ?? "null";
        Add(new(description, e, a, e == a));
    }

    public void True(string description, bool ok, string actual) => Add(new(description, "se cumple", ok ? "se cumple" : actual, ok));

    public void Status(Resp r, int status, string? code = null, string? message = null, string step = "Respuesta")
    {
        Eq($"{step}: HTTP", status, r.Status);
        if (code is not null) Eq($"{step}: code", code, r["code"]);
        if (message is not null) Eq($"{step}: message", message, r["message"]);
    }

    // ---------- Acciones del negocio ----------

    public static readonly object D1 = new { addressLine = "Av. Larco 123", district = "Miraflores", phone = "987654321" };
    public static readonly object D2 = new { addressLine = "Jr. Unión 456", district = "Lima", phone = "912345678" };
    public static object Addr(string line, string district, string phone) => new { addressLine = line, district, phone };
    public static string NewKey() => Guid.NewGuid().ToString();

    /// <summary>Carga los datos de la sección 1.1 con el reloj detenido, o solo los productos indicados.</summary>
    public Task Reset(params string[] only) => Control("reset", new { productIds = only.Length == 0 ? null : only, freeze = true });
    public Task Product(string id, decimal? price = null, decimal? discount = null, int? stock = null) => Control($"products/{id}", new { price, discount, stock });
    public Task Advance(double minutes, double seconds = 0) => Control("clock", new { advanceSeconds = minutes * 60 + seconds });
    public Task SetClock(string at) => Control("clock", new { at, advanceSeconds = 0 });
    public Task Expire() => Control("expire");
    public Task Fault(bool enabled) => Control("fault", new { enabled });
    public Task Payment(string orderId, string action) => Control($"orders/{orderId}/payment", new { action });

    public async Task<string> Seed(string customer, string status, string createdAt, string product = "P01", int quantity = 1) =>
        (await Control("orders", new { customer, status, createdAt, items = new Dictionary<string, int> { [product] = quantity }, address = D1 }))["id"]!;

    /// <summary>Agrega productos como precondición, por ejemplo "P01×2, P03×1".</summary>
    public async Task Fill(string lines, string user = "A")
    {
        foreach (var l in lines.Split(", "))
        {
            var p = l.Split('×');
            var r = await AddItem(p[0], int.Parse(p[1]), user);
            if (r.Status != 200) Eq($"Precondición: agregar {l} al carrito de {user}", 200, r.Status);
        }
    }

    public Task<Resp> AddItem(string product, object quantity, string user = "A", string? key = null) =>
        Send("POST", "/cart/items", new { productId = product, quantity }, user, key ?? NewKey());
    public Task<Resp> Patch(string product, int quantity, string user = "A") => Send("PATCH", $"/cart/items/{product}", new { quantity }, user);
    public Task<Resp> Delete(string product, string user = "A") => Send("DELETE", $"/cart/items/{product}", null, user);
    public Task<Resp> Cart(string user = "A") => Send("GET", "/cart", null, user);
    public Task<Resp> Summary() => Send("GET", "/cart/summary");
    public Task<Resp> Orders(string user = "A", string query = "") => Send("GET", "/orders" + query, null, user);
    public Task<Resp> Detail(string? id, string user = "A") => Send("GET", $"/orders/{id}", null, user);
    public Task<Resp> GetProduct(string id) => Send("GET", $"/products/{id}", null, null);

    public static object[] Prices(string prices) => prices.Length == 0 ? [] :
        prices.Split(", ").Select(x => x.Split(':')).Select(x => (object)new { productId = x[0], unitPrice = x[1] }).ToArray();

    public Task<Resp> Order(string total, string prices, object? address = null, string? key = null, string user = "A") =>
        Send("POST", "/orders", new { expectedPrices = Prices(prices), expectedTotal = total, shippingAddress = address ?? D1 }, user, key ?? NewKey());

    // ---------- Comprobaciones compuestas ----------

    public async Task CartIs(string lines, string user = "A") => Eq($"Carrito de {user}", lines.Length == 0 ? "vacío" : lines, (await Cart(user)).Lines is { Length: > 0 } l ? l : "vacío");
    public async Task StockIs(string product, int stock) => Eq($"Stock de {product}", stock, (await GetProduct(product))["stock"]);
    public async Task OrderCount(int count, string user = "A") => Eq($"Cantidad de pedidos de {user}", count, (await Orders(user))["totalItems"]);

    public void AmountsAre(Resp r, string subtotal, string discount, string igv, string shipping, string total, string prefix = "")
    {
        Eq("subtotal", subtotal, r[prefix + "subtotal"]);
        Eq("discount", discount, r[prefix + "discount"]);
        Eq("igv", igv, r[prefix + "igv"]);
        Eq("shipping", shipping, r[prefix + "shipping"]);
        Eq("total", total, r[prefix + "total"]);
    }
}
