using Microsoft.Data.Sqlite;
using ShopNow.Api;
using ShopNow.Web;

// Tienda de demostración: cualquiera puede entrar como cliente de prueba, así que solo debe usarse en este equipo.
Console.OutputEncoding = System.Text.Encoding.UTF8;
var local = new[] { "--urls", "http://localhost:5080", "--AllowedHosts", "localhost;127.0.0.1" };
try
{
    using var app = ApiHost.Build([.. local, .. args], OpenStorage, Shop.Map);
    await app.StartAsync();
    Console.WriteLine($"ShopNow está abierta en {string.Join(", ", app.Urls)}");
    Console.WriteLine("Para cerrarla, pulsa Ctrl+C.");
    await app.WaitForShutdownAsync();
    return 0;
}
catch (SqliteException e) when (e.SqliteErrorCode is 5 or 6) // SQLITE_BUSY, SQLITE_LOCKED
{
    Console.Error.WriteLine("La tienda ya está abierta en otra ventana. Ciérrala antes de iniciarla de nuevo.");
    return 1;
}
catch (IOException e) when (e.InnerException is Microsoft.AspNetCore.Connections.AddressInUseException)
{
    Console.Error.WriteLine("El puerto está ocupado. Usa otro, por ejemplo: --urls http://localhost:5090");
    return 1;
}

static IStorage OpenStorage(IConfiguration c)
{
    var path = c["BaseDeDatos"] ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "ShopNow-datos", "shopnow.db");
    var storage = new SqliteStorage(path);
    if (c.GetValue<bool>("ReiniciarDatos")) storage.Save(new([], [], [], [], []) { ReplaceAll = true });
    return storage;
}

public static class Shop
{
    /// <summary>Páginas y operaciones de la demostración. No forman parte del contrato de la API.</summary>
    public static void Map(WebApplication app, Store store, Tokens tokens)
    {
        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = x => x.Context.Response.Headers.CacheControl = "no-cache" });

        var demo = app.MapGroup("/demo");

        demo.MapGet("/options", () => new
        {
            customers = store.Customers().Select(c => new { c.Id, c.Name }),
            categories = store.Categories(),
            districts = Parse.DistrictList,
            freeShippingFrom = store.Rules.FreeShippingFrom,
            minimumSubtotal = store.Rules.MinimumSubtotal
        });

        demo.MapPost("/session", (SessionBody b) =>
            store.CustomerExists(b.Customer ?? "") ? new { token = tokens.Issue(b.Customer!, TimeSpan.FromHours(8)) } : throw ApiException.Unauthorized());

        Order Own(HttpRequest r, Guid id)
        {
            var customer = tokens.Validate(r.Headers.Authorization) ?? throw ApiException.Unauthorized();
            return store.GetOrder(customer, id);
        }
        static object Payment(Order o) => new { status = o.Status, started = o.PaymentStartedAt is not null, deadline = o.Deadline };

        demo.MapGet("/orders/{id:guid}/payment", (HttpRequest r, Guid id) => Payment(Own(r, id)));
        demo.MapPost("/orders/{id:guid}/payment", (HttpRequest r, Guid id, PaymentAction b) =>
        {
            var order = Own(r, id);
            // Otra pestaña pudo resolver el pago: se devuelve la situación actual en lugar de un error
            if (order.Status != "PENDIENTE" || b.Action == "start" && order.PaymentStartedAt is not null) return Payment(order);
            if (b.Action == "approve" && order.PaymentStartedAt is null) throw ApiException.Invalid("action");
            return Payment(store.Payment(id, b.Action ?? ""));
        });
    }
}

record SessionBody(string? Customer);
record PaymentAction(string? Action);
