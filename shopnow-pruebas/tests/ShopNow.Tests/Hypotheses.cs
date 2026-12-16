using System.Text.RegularExpressions;

namespace ShopNow.Tests;

/// <summary>Las 16 hipótesis de "Sesiones exploratorias - ShopNow.md", automatizadas. No sustituyen la exploración de una persona.</summary>
public static class Hypotheses
{
    public static readonly Dictionary<string, (string Title, string Expected, Func<Ctx, Task> Run)> All = new()
    {
        ["HYP-02"] = ("Reintento después de perder la conexión", "El reintento devuelve 200 con el único pedido; no devuelve EMPTY_CART", async t =>
        {
            await t.Fill("P01×1");
            var body = new { expectedPrices = Ctx.Prices("P01:100.00"), expectedTotal = "130.00", shippingAddress = Ctx.D1 };
            await t.SendAndDrop("/orders", body, "HYP-02");
            var r = await t.Send("POST", "/orders", body, key: "HYP-02");
            t.Status(r, 200, step: "Reintento");
            t.Eq("Historial", r["id"], (await t.Orders()).Ids());
            await t.StockIs("P01", 9);
        }),
        ["HYP-04"] = ("Reintento con los campos del JSON en otro orden", "200 con el mismo id", async t =>
        {
            await t.Fill("P01×1");
            var a = await t.Order("130.00", "P01:100.00", key: "HYP-04");
            var b = await t.Send("POST", "/orders", """
                { "shippingAddress": { "phone": "987654321", "district": "Miraflores", "addressLine": "Av. Larco 123" },
                  "expectedTotal": "130.00", "expectedPrices": [ { "unitPrice": "100.00", "productId": "P01" } ] }
                """, key: "HYP-04");
            t.Status(a, 201, step: "Original");
            t.Status(b, 200, step: "Reintento");
            t.Eq("Mismo id", a["id"], b["id"]);
        }),
        ["HYP-05"] = ("Reintento al agregar un producto", "El carrito tiene 2 unidades, no 4", async t =>
        {
            t.Status(await t.AddItem("P01", 2, key: "HYP-05"), 200, step: "Original");
            t.Status(await t.AddItem("P01", 2, key: "HYP-05"), 200, step: "Reintento");
            await t.CartIs("P01×2");
        }),
        ["HYP-06"] = ("Reintento de un pedido vencido", "200 con el mismo id, estado CANCELADO y stock 10", async t =>
        {
            await t.Fill("P01×1");
            var a = await t.Order("130.00", "P01:100.00", key: "HYP-06");
            await t.Advance(31);
            var b = await t.Order("130.00", "P01:100.00", key: "HYP-06");
            t.Status(b, 200, step: "Reintento");
            t.Eq("Mismo id", a["id"], b["id"]);
            t.Eq("Estado", "CANCELADO", b["status"]);
            await t.OrderCount(1);
            await t.StockIs("P01", 10);
        }),
        ["HYP-08"] = ("Agregar unidades desde dos dispositivos a la vez", "Un 200, un 422 MAX_QUANTITY_EXCEEDED y 3 unidades", async t =>
        {
            var r = await Task.WhenAll(t.AddItem("P01", 3), t.AddItem("P01", 3));
            t.Eq("Códigos HTTP", "200, 422", string.Join(", ", r.Select(x => x.Status).Order()));
            t.Eq("code del rechazo", "MAX_QUANTITY_EXCEEDED", r.FirstOrDefault(x => x.Status == 422)?["code"]);
            await t.CartIs("P01×3");
        }),
        ["HYP-09"] = ("Agregar un producto mientras se crea el pedido", "P06 siempre queda en el carrito y nunca entra en el pedido", async t =>
        {
            for (var i = 1; i <= 10; i++)
            {
                await t.Reset();
                await t.Fill("P01×1");
                var r = await Task.WhenAll(t.Order("130.00", "P01:100.00"), t.AddItem("P06", 1));
                t.Eq($"Ronda {i}: agregar P06", 200, r[1].Status);
                t.Eq($"Ronda {i}: carrito", r[0].Status == 201 ? "P06×1" : "P01×1, P06×1", (await t.Cart()).Lines);
                if (r[0].Status == 201) t.Eq($"Ronda {i}: pedido", "P01×1", r[0].Lines);
                else t.Status(r[0], 400, "INVALID_PARAMETER", step: $"Ronda {i}: pedido rechazado");
            }
        }),
        ["HYP-10"] = ("Dos clientes compran los mismos productos en orden inverso", "Sin 500 ni 504; P01 y P06 terminan con stock 0", async t =>
        {
            for (var i = 1; i <= 5; i++)
            {
                await t.Fill("P01×1, P06×1");
                await t.Fill("P06×1, P01×1", "B");
                var r = await Task.WhenAll(t.Order("153.60", "P01:100.00, P06:20.00"), t.Order("153.60", "P06:20.00, P01:100.00", user: "B"));
                t.Eq($"Ronda {i}: códigos HTTP", "201, 201", string.Join(", ", r.Select(x => x.Status)));
                foreach (var o in r.Where(x => x.Status == 201)) await t.Payment(o["id"]!, "approve");
            }
            await t.StockIs("P01", 0);
            await t.StockIs("P06", 0);
        }),
        ["HYP-11"] = ("Un pedido vence mientras otro cliente compra la misma unidad", "Stock 0 si B recibe 201; 1 si recibe 409", async t =>
        {
            await t.Fill("P21×1");
            await t.Fill("P21×1", "B");
            var a = await t.Order("82.80", "P21:60.00");
            t.Eq("Precondición: pedido de A", 201, a.Status);
            await t.Advance(30);
            var order = t.Order("82.80", "P21:60.00", user: "B");
            await Task.WhenAll(t.Expire(), order);
            t.True("B recibe 201 o 409", order.Result.Status is 201 or 409, order.Result.Status.ToString());
            t.Eq("Pedido de A", "CANCELADO", (await t.Detail(a["id"]))["status"]);
            await t.StockIs("P21", order.Result.Status == 201 ? 0 : 1);
        }),
        ["HYP-12"] = ("El precio cambia después de la compra", "El pedido conserva el precio 100.00 y el total 130.00", async t =>
        {
            await t.Fill("P01×1");
            var a = await t.Order("130.00", "P01:100.00");
            await t.Product("P01", price: 120m);
            var d = await t.Detail(a["id"]);
            t.Eq("Precio", "100.00", d["items.0.unitPrice"]);
            t.Eq("Total", "130.00", d["amounts.total"]);
        }),
        ["HYP-13"] = ("Vencimiento cerca de la medianoche", "expiresAt equivale a las 00:15 del día siguiente, hora de Perú", async t =>
        {
            await t.SetClock("2026-12-15T23:45:00-05:00");
            await t.Fill("P01×1");
            var a = await t.Order("130.00", "P01:100.00");
            t.Eq("createdAt (UTC)", "2026-12-16 04:45:00", Utc(a["createdAt"]));
            t.Eq("expiresAt (UTC)", "2026-12-16 05:15:00", Utc(a["expiresAt"]));
            await t.Advance(29);
            t.Eq("Estado a los 29 min", "PENDIENTE", (await t.Detail(a["id"]))["status"]);
            await t.Advance(1);
            t.Eq("Estado a los 30 min", "CANCELADO", (await t.Detail(a["id"]))["status"]);
        }),
        ["HYP-16"] = ("La cantidad cambia en otro dispositivo antes de confirmar", "409 PRICE_CHANGED con un total de 236.00", async t =>
        {
            await t.Fill("P01×1");
            t.Status(await t.Patch("P01", 2), 200, step: "Otra sesión");
            var r = await t.Order("130.00", "P01:100.00");
            t.Status(r, 409, "PRICE_CHANGED");
            t.Eq("Total actualizado", "236.00", r["amounts.total"]);
            await t.OrderCount(0);
        }),
        ["HYP-17"] = ("Producto repetido en expectedPrices", "400 INVALID_PARAMETER", async t =>
        {
            await t.Fill("P01×1");
            t.Status(await t.Order("130.00", "P01:100.00, P01:1.00"), 400, "INVALID_PARAMETER");
            await t.OrderCount(0);
        }),
        ["HYP-18"] = ("Caracteres especiales en la dirección", "El texto guardado es igual al enviado", async t =>
        {
            const string line = "Av. O'Higgins 100 <b>Dpto. 2</b> 😀";
            await t.Fill("P01×1");
            var a = await t.Order("130.00", "P01:100.00", Ctx.Addr(line, "Miraflores", "987654321"));
            t.Status(a, 201);
            t.Eq("addressLine", line, (await t.Detail(a["id"]))["shippingAddress.addressLine"]);
        }),
        ["HYP-19"] = ("Formato de los importes según el idioma", "Siempre punto decimal y sin separador de miles", async t =>
        {
            await t.Product("P01", price: 1234.5m);
            await t.Fill("P01×1");
            foreach (var language in new[] { "es-PE", "es-ES", "en-US" })
            {
                var r = await t.Send("GET", "/cart/summary", language: language);
                foreach (var f in new[] { "subtotal", "discount", "igv", "shipping", "total" })
                    t.True($"{language}: {f}", Regex.IsMatch(r[f] ?? "", @"^\d+\.\d{2}$"), r[f] ?? "ausente");
                t.Eq($"{language}: subtotal", "1234.50", r["subtotal"]);
            }
        }),
        ["HYP-20"] = ("Enviar el identificador de otro cliente", "400 en el pedido; GET /cart muestra el carrito de A", async t =>
        {
            await t.Fill("P01×1");
            await t.Fill("P03×1", "B");
            t.Status(await t.Send("POST", "/orders", new { customerId = "B", expectedPrices = Ctx.Prices("P01:100.00"), expectedTotal = "130.00", shippingAddress = Ctx.D1 }, key: Ctx.NewKey()), 400, "INVALID_PARAMETER");
            t.Eq("Carrito mostrado", "P01×1", (await t.Send("GET", "/cart?customerId=B")).Lines);
            await t.OrderCount(0);
            await t.OrderCount(0, "B");
        }),
        ["HYP-21"] = ("Credencial vencida o alterada", "401 UNAUTHORIZED en todos los casos", async t =>
        {
            await t.Fill("P01×1");
            var expired = await t.Token("A", -1);
            var valid = await t.Token("A");
            var dot = valid.LastIndexOf('.') + 1;
            var altered = valid[..dot] + (valid[dot] == 'A' ? 'B' : 'A') + valid[(dot + 1)..];
            foreach (var (name, token) in new[] { ("vencido", expired), ("alterado", altered) })
            {
                t.Status(await t.Send("GET", "/cart", token: token), 401, "UNAUTHORIZED", step: $"GET /cart, token {name}");
                t.Status(await t.Send("POST", "/orders", new { expectedPrices = Ctx.Prices("P01:100.00"), expectedTotal = "130.00", shippingAddress = Ctx.D1 },
                    key: Ctx.NewKey(), token: token), 401, "UNAUTHORIZED", step: $"POST /orders, token {name}");
            }
            await t.OrderCount(0);
        })
    };

    static string? Utc(string? s) => DateTimeOffset.TryParse(s, out var d) ? d.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss") : null;
}
