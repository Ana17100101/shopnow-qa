using ShopNow.Api;

await ApiHost.Build(args).RunAsync();

public static class ApiHost
{
    /// <param name="storage">Almacenamiento permanente; sin él, los datos se pierden al cerrar.</param>
    /// <param name="extend">Añade páginas y operaciones que no son parte del contrato.</param>
    public static WebApplication Build(string[] args, Func<IConfiguration, IStorage>? storage = null, Action<WebApplication, Store, Tokens>? extend = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args, ContentRootPath = AppContext.BaseDirectory });
        var store = new Store(builder.Configuration.GetSection("Rules").Get<Rules>() ?? new(), storage?.Invoke(builder.Configuration));
        var tokens = new Tokens();
        var csv = Path.Combine(AppContext.BaseDirectory, "catalogo.csv");
        if (!store.Restore()) store.Reset(csv, null, false);
        builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Encoder = Json.Options.Encoder);
        builder.Services.AddSingleton(store);
        builder.Services.AddHostedService<ExpirationWorker>();

        var app = builder.Build();
        app.Use(async (ctx, next) =>
        {
            try { await next(ctx); }
            catch (ApiException e)
            {
                var body = new Dictionary<string, object?> { ["code"] = e.Code, ["message"] = e.Message };
                if (e.Field is not null) body["field"] = e.Field;
                foreach (var p in e.Extra?.GetType().GetProperties() ?? []) body[p.Name] = p.GetValue(e.Extra);
                ctx.Response.StatusCode = e.Status;
                await ctx.Response.WriteAsJsonAsync(body, Json.Options);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                app.Logger.LogError("{Error}", e.Message);
                ctx.Response.StatusCode = 500;
                await ctx.Response.WriteAsJsonAsync(new { code = "INTERNAL_ERROR", message = "Ocurrió un error. Inténtalo de nuevo." }, Json.Options);
            }
        });
        app.UseRouting();

        string Auth(HttpRequest r) =>
            tokens.Validate(r.Headers.Authorization) is { } c && store.CustomerExists(c) ? c : throw ApiException.Unauthorized();

        var v1 = app.MapGroup("/v1");

        // HU-01 Catálogo
        v1.MapGet("/products", (HttpRequest r) =>
        {
            var page = Parse.Page(r);
            var (items, total) = store.ListProducts(page, Parse.Category(r));
            return Json.Page(items, page, total, Json.Product);
        });
        v1.MapGet("/products/{id}", (string id) => Json.ProductDetail(store.GetProduct(Parse.ProductId(id))));

        // HU-02 Carrito
        v1.MapGet("/cart", (HttpRequest r) => Json.Cart(store.GetCart(Auth(r))));
        v1.MapGet("/cart/summary", (HttpRequest r) => Json.Amounts(store.GetSummary(Auth(r))));
        v1.MapPost("/cart/items", async (HttpRequest r) =>
        {
            var customer = Auth(r);
            var key = Parse.Key(r);
            var body = await Parse.Body(r, "productId", "quantity");
            return Json.Cart(store.AddItem(customer, key, Parse.ProductId(body), Parse.Quantity(body)));
        });
        v1.MapPatch("/cart/items/{id}", async (HttpRequest r, string id) =>
        {
            var customer = Auth(r);
            var body = await Parse.Body(r, "quantity");
            return Json.Cart(store.UpdateItem(customer, Parse.ProductId(id), Parse.Quantity(body)));
        });
        v1.MapDelete("/cart/items/{id}", (HttpRequest r, string id) => Json.Cart(store.RemoveItem(Auth(r), Parse.ProductId(id))));

        // HU-03 y HU-04 Pedidos
        v1.MapPost("/orders", async (HttpRequest r) =>
        {
            var customer = Auth(r);
            var key = Parse.Key(r);
            var request = Parse.Order(await Parse.Body(r, "expectedPrices", "expectedTotal", "shippingAddress"));
            var (order, created) = store.CreateOrder(customer, key, request);
            return Results.Json(Json.Order(order), statusCode: created ? 201 : 200);
        });
        v1.MapGet("/orders", (HttpRequest r) =>
        {
            var customer = Auth(r);
            var page = Parse.Page(r);
            var (items, total) = store.ListOrders(customer, page);
            return Json.Page(items, page, total, Json.Order);
        });
        v1.MapGet("/orders/{id}", (HttpRequest r, string id) =>
        {
            var customer = Auth(r);
            return Json.Order(store.GetOrder(customer, Guid.TryParseExact(id, "D", out var g) ? g : throw ApiException.Invalid("orderId")));
        });

        // Control de pruebas. No forma parte del contrato y está desactivado por defecto.
        if (builder.Configuration.GetValue<bool>("TestControls"))
        {
            var t = app.MapGroup("/__test");
            t.MapPost("/reset", (ResetBody b) => store.Reset(csv, b.ProductIds?.ToHashSet(), b.Freeze));
            t.MapPost("/volume", (VolumeBody b) => store.LoadVolume(b.Products, b.Customers));
            t.MapPost("/products/{id}", (string id, ProductBody b) => store.SetProduct(id, b.Price, b.Discount, b.Stock));
            t.MapPost("/clock", (ClockBody b) => store.SetClock(b.At, b.AdvanceSeconds));
            t.MapPost("/expire", () => new { cancelled = store.ExpireDue() });
            t.MapPost("/fault", (FaultBody b) => store.SetFault(b.Enabled));
            t.MapPost("/orders", (SeedBody b) => Json.Order(store.Seed(b.Customer, b.Status, b.CreatedAt, b.Items, b.Address)));
            t.MapPost("/orders/{id:guid}/payment", (Guid id, PaymentBody b) => Json.Order(store.Payment(id, b.Action)));
            t.MapPost("/token", (TokenBody b) => new { token = tokens.Issue(b.Customer, TimeSpan.FromMinutes(b.Minutes)) });
        }
        extend?.Invoke(app, store, tokens);
        return app;
    }
}

record ResetBody(string[]? ProductIds, bool Freeze);
record VolumeBody(int Products, int Customers);
record ProductBody(decimal? Price, decimal? Discount, int? Stock);
record ClockBody(DateTimeOffset? At, double AdvanceSeconds);
record FaultBody(bool Enabled);
record SeedBody(string Customer, string Status, DateTimeOffset CreatedAt, Dictionary<string, int> Items, Address Address);
record PaymentBody(string Action);
record TokenBody(string Customer, double Minutes);

/// <summary>Cancela los pedidos vencidos aunque nadie los consulte.</summary>
sealed class ExpirationWorker(Store store) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(ct)) store.ExpireDue();
    }
}
