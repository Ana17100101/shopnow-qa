using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace ShopNow.Tests;

public sealed record LoadRow(string Operation, int Requests, int Errors, double P50, double P95, double P99, double Max);
public sealed record LoadResult(string Date, int Users, int RampSeconds, int DurationSeconds, int Requests, int Errors, double ErrorRate,
    double RequestsPerSecond, bool Passed, List<LoadRow> Rows, Dictionary<string, int> ErrorDetail);

/// <summary>
/// PERF-01: 50 usuarios durante 10 minutos, tras 1 minuto de subida que no se mide.
/// Cada usuario espera de 0,5 a 1,5 segundos entre acciones; el documento no define esa pausa.
/// </summary>
public static class Load
{
    public static async Task<LoadResult> Run(string baseUrl, int users, int ramp, int duration)
    {
        using var http = new HttpClient(new SocketsHttpHandler { MaxConnectionsPerServer = users * 2 }) { Timeout = TimeSpan.FromSeconds(30) };
        async Task Control(string path, object body) => (await http.PostAsJsonAsync($"{baseUrl}/__test/{path}", body)).EnsureSuccessStatusCode();
        const int customers = 200_000;
        await Control("reset", new { freeze = false });
        await Control("volume", new { products = 1000, customers });

        var samples = new ConcurrentBag<(string Op, double Ms, string? Error)>();
        var next = 0;
        var clock = Stopwatch.StartNew();
        var end = TimeSpan.FromSeconds(ramp + duration);

        async Task<string> Customer()
        {
            var id = $"C{Interlocked.Increment(ref next)}";
            var r = await http.PostAsJsonAsync($"{baseUrl}/__test/token", new { customer = id, minutes = 120 });
            return (await r.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!;
        }

        async Task<JsonElement?> Call(string op, string method, string path, int expected, string? token = null, object? body = null)
        {
            using var request = new HttpRequestMessage(new(method), $"{baseUrl}/v1{path}");
            if (token is not null) request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
            if (method == "POST") request.Headers.TryAddWithoutValidation("Idempotency-Key", Guid.NewGuid().ToString());
            if (body is not null) request.Content = JsonContent.Create(body);
            var measured = clock.Elapsed.TotalSeconds >= ramp;
            var watch = Stopwatch.StartNew();
            string? error = null;
            JsonElement? result = null;
            try
            {
                using var response = await http.SendAsync(request);
                result = await response.Content.ReadFromJsonAsync<JsonElement>();
                if ((int)response.StatusCode != expected) { error = $"{op}: HTTP {(int)response.StatusCode}"; result = null; }
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException) { error = $"{op}: {e.GetType().Name}"; }
            if (measured) samples.Add((op, watch.Elapsed.TotalMilliseconds, error));
            return result;
        }

        async Task User(int index)
        {
            var random = new Random(index);
            await Task.Delay(TimeSpan.FromSeconds((double)ramp * index / users));
            var cart = await Customer();
            var history = cart;
            var added = 0;
            string Product() => $"P{random.Next(1, 1001):0000}";
            while (clock.Elapsed < end)
            {
                // Por cada 90 acciones: 70 de catálogo, 10 de carrito, 5 pedidos y 5 historiales.
                // Cada pedido añade 2 solicitudes de carrito: el total es 70% catálogo, 20% carrito y 10% pedidos e historial.
                switch (random.Next(90))
                {
                    case < 35: await Call("GET /products", "GET", $"/products?page={random.Next(1, 201)}", 200); break;
                    case < 70: await Call("GET /products/{productId}", "GET", $"/products/{Product()}", 200); break;
                    case < 75:
                        if (added++ == 10) { cart = await Customer(); added = 1; } // Evita superar 5 unidades de un producto
                        await Call("POST /cart/items", "POST", "/cart/items", 200, cart, new { productId = Product(), quantity = 1 });
                        break;
                    case < 80: await Call("GET /cart/summary", "GET", "/cart/summary", 200, cart); break;
                    case < 85:
                        var buyer = await Customer(); // Siempre un cliente sin pedidos pendientes
                        var items = await Call("POST /cart/items", "POST", "/cart/items", 200, buyer, new { productId = Product(), quantity = 1 });
                        var summary = await Call("GET /cart/summary", "GET", "/cart/summary", 200, buyer);
                        if (items is null || summary is null) break;
                        var line = items.Value.GetProperty("items")[0];
                        await Call("POST /orders", "POST", "/orders", 201, buyer, new
                        {
                            expectedPrices = new[] { new { productId = line.GetProperty("productId").GetString(), unitPrice = line.GetProperty("unitPrice").GetString() } },
                            expectedTotal = summary.Value.GetProperty("total").GetString(),
                            shippingAddress = Ctx.D1
                        });
                        history = buyer;
                        break;
                    default: await Call("GET /orders", "GET", "/orders", 200, history); break;
                }
                await Task.Delay(random.Next(500, 1501));
            }
        }

        await Task.WhenAll(Enumerable.Range(0, users).Select(User));

        static double Percentile(double[] sorted, double p) => Math.Round(sorted[(int)Math.Ceiling(sorted.Length * p) - 1], 1);
        var rows = samples.GroupBy(s => s.Op).OrderBy(g => g.Key).Select(g =>
        {
            var ms = g.Select(s => s.Ms).Order().ToArray();
            return new LoadRow(g.Key, ms.Length, g.Count(s => s.Error is not null), Percentile(ms, .5), Percentile(ms, .95), Percentile(ms, .99), Math.Round(ms[^1], 1));
        }).ToList();
        var total = samples.Count;
        var errors = rows.Sum(r => r.Errors);
        var rate = total == 0 ? 100 : Math.Round(100.0 * errors / total, 3);
        return new(DateTime.Now.ToString("yyyy-MM-dd HH:mm"), users, ramp, duration, total, errors, rate, Math.Round((double)total / duration, 1),
            rows.Count == 6 && rate <= 1 && rows.All(r => r.P95 <= 2000), rows,
            samples.Where(s => s.Error is not null).GroupBy(s => s.Error!).ToDictionary(g => g.Key, g => g.Count()));
    }
}
