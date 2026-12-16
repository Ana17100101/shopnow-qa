namespace ShopNow.Tests;

/// <summary>
/// Los 125 casos de "Casos de prueba - ShopNow.md". Los valores esperados se copiaron del documento,
/// no se calculan con las fórmulas de la API. Antes de cada caso se cargan los datos de la sección 1.1.
/// </summary>
public static class Cases
{
    static string Range(int from, int to) => string.Join(", ", Enumerable.Range(from, to - from + 1).Select(i => $"P{i:00}"));
    static string[] P(int from, int to) => Range(from, to).Split(", ");
    const string Missing = "00000000-0000-4000-8000-000000000000";

    public static readonly Dictionary<string, Func<Ctx, Task>> All = new()
    {
        // ---------- HU-01: Catálogo ----------
        ["TC-001"] = async t =>
        {
            await t.Reset(P(1, 12));
            var r = await t.Send("GET", "/products?page=1", user: null);
            t.Status(r, 200);
            t.Eq("Productos de la página", Range(1, 5), r.Ids());
            foreach (var i in r.Items)
                foreach (var f in new[] { "id", "name", "description", "price", "category", "stock", "availability" })
                    t.True($"{i["id"]} incluye {f}", i[f] is not null, "ausente");
            t.Eq("Nombre de P01", "Teclado", r["items.0.name"]);
        },
        ["TC-002"] = async t =>
        {
            await t.Reset(P(1, 5));
            var r = await t.Send("GET", "/products?page=1", user: null);
            t.Status(r, 200);
            t.Eq("Productos mostrados", 5, r.Items.Count);
            t.Eq("totalItems", 5, r["totalItems"]);
            t.Eq("totalPages", 1, r["totalPages"]);
        },
        ["TC-003"] = async t =>
        {
            await t.Reset(P(1, 6));
            var p1 = await t.Send("GET", "/products?page=1", user: null);
            var p2 = await t.Send("GET", "/products?page=2", user: null);
            t.Status(p1, 200, step: "Página 1");
            t.Status(p2, 200, step: "Página 2");
            t.Eq("Página 1", Range(1, 5), p1.Ids());
            t.Eq("Página 2", "P06", p2.Ids());
            t.Eq("totalPages", 2, p1["totalPages"]);
        },
        ["TC-004"] = async t =>
        {
            await t.Reset(P(1, 12));
            var ids = new List<string>();
            foreach (var (page, count) in new[] { (1, 5), (2, 5), (3, 2) })
            {
                var r = await t.Send("GET", $"/products?page={page}", user: null);
                t.Status(r, 200, step: $"Página {page}");
                t.Eq($"Productos de la página {page}", count, r.Items.Count);
                ids.AddRange(r.Items.Select(i => i["id"]!.ToString()));
            }
            t.Eq("Los 12 aparecen una sola vez", Range(1, 12), string.Join(", ", ids.Order()));
        },
        ["TC-005"] = async t =>
        {
            await t.Reset(P(1, 12));
            var r = await t.Send("GET", "/products?page=4", user: null);
            t.Status(r, 200);
            t.Eq("items", "[]", r["items"]);
            t.Eq("totalPages", 3, r["totalPages"]);
        },
        ["TC-006"] = t => InvalidCatalogPage(t, "0"),
        ["TC-007"] = t => InvalidCatalogPage(t, "abc"),
        ["TC-008"] = async t =>
        {
            await t.Reset(P(1, 12));
            var r = await t.Send("GET", "/products?page=1", user: null);
            t.Status(r, 200);
            var p = r.Items.FirstOrDefault(i => i["id"]!.ToString() == "P02");
            t.Eq("Stock de P02", 0, p?["stock"]);
            t.Eq("Disponibilidad de P02", "AGOTADO", p?["availability"]);
        },
        ["TC-009"] = async t =>
        {
            await t.Reset("P21");
            var r = await t.Send("GET", "/products?page=1", user: null);
            t.Status(r, 200);
            t.Eq("Producto", "P21", r["items.0.id"]);
            t.Eq("Stock de P21", 1, r["items.0.stock"]);
            t.Eq("Disponibilidad de P21", "DISPONIBLE", r["items.0.availability"]);
        },
        ["TC-010"] = async t =>
        {
            await t.Reset(P(1, 12));
            await t.Product("P01", price: 120m);
            var r = await t.Send("GET", "/products?page=1", user: null);
            t.Status(r, 200);
            t.Eq("Producto", "P01", r["items.0.id"]);
            t.Eq("Precio de P01", "120.00", r["items.0.price"]);
        },
        ["TC-084"] = async t =>
        {
            await t.Reset(P(1, 12));
            var r = await t.Send("GET", "/products?category=accesorios&page=1", user: null);
            t.Status(r, 200);
            t.Eq("Productos", "P02, P03", r.Ids());
            t.Eq("Disponibilidad de P02", "AGOTADO", r["items.0.availability"]);
            t.Eq("totalItems", 2, r["totalItems"]);
        },
        ["TC-085"] = async t =>
        {
            await t.Reset(P(1, 12));
            var r = await t.Send("GET", "/products?category=juguetes&page=1", user: null);
            t.Status(r, 200);
            t.Eq("items", "[]", r["items"]);
            t.Eq("totalItems", 0, r["totalItems"]);
            t.Eq("totalPages", 0, r["totalPages"]);
        },
        ["TC-086"] = async t =>
        {
            await t.Reset(P(1, 12));
            var p1 = await t.Send("GET", "/products?category=general&page=1", user: null);
            var p2 = await t.Send("GET", "/products?category=general&page=2", user: null);
            t.Status(p1, 200, step: "Página 1");
            t.Status(p2, 200, step: "Página 2");
            t.Eq("Página 1", "P01, P04, P05, P06, P07", p1.Ids());
            t.Eq("Página 2", "P12", p2.Ids());
            t.Eq("totalItems", 6, p1["totalItems"]);
            t.Eq("totalPages", 2, p1["totalPages"]);
        },
        ["TC-087"] = async t =>
        {
            var r = await t.GetProduct("P03");
            t.Status(r, 200);
            foreach (var (f, v) in new[] { ("id", "P03"), ("name", "Mouse"), ("price", "40.00"), ("stock", "5"), ("availability", "DISPONIBLE"), ("category", "accesorios"), ("currentDiscount.percentage", "10") })
                t.Eq(f, v, r[f]);
            t.True("Tiene description", !string.IsNullOrEmpty(r["description"]), "ausente");
        },
        ["TC-088"] = async t =>
        {
            var r = await t.GetProduct("P02");
            t.Status(r, 200);
            foreach (var (f, v) in new[] { ("id", "P02"), ("price", "80.00"), ("stock", "0"), ("availability", "AGOTADO") }) t.Eq(f, v, r[f]);
            t.True("currentDiscount está presente y es null", r.Has("currentDiscount") && r["currentDiscount"] is null, r["currentDiscount"] ?? "ausente");
        },
        ["TC-089"] = async t => t.Status(await t.GetProduct("P99999999"), 404, "PRODUCT_NOT_FOUND", "El producto no fue encontrado."),
        ["TC-090"] = async t => t.Status(await t.GetProduct("ABC"), 400, "INVALID_PARAMETER"),

        // ---------- HU-02A: Carrito ----------
        ["TC-011"] = async t =>
        {
            t.Status(await t.AddItem("P01", 1), 200);
            var c = await t.Cart();
            t.Eq("Carrito", "P01×1", c.Lines);
            t.Eq("unitPrice", "100.00", c["items.0.unitPrice"]);
        },
        ["TC-012"] = t => AddOk(t, "P01", 5, "P01×5"),
        ["TC-013"] = t => AddRejected(t, "P01", 0, 422, "INVALID_QUANTITY", "La cantidad debe ser mayor que cero."),
        ["TC-014"] = t => AddRejected(t, "P01", 6, 422, "MAX_QUANTITY_EXCEEDED", "Puedes comprar hasta 5 unidades del mismo producto."),
        ["TC-015"] = t => AddOk(t, "P04", 3, "P04×3"),
        ["TC-016"] = t => AddRejected(t, "P04", 4, 422, "INSUFFICIENT_STOCK", "No hay stock suficiente."),
        ["TC-017"] = t => AddRejected(t, "P02", 1, 422, "INSUFFICIENT_STOCK"),
        ["TC-018"] = async t => { await t.Fill("P01×3"); await AddOk(t, "P01", 2, "P01×5"); },
        ["TC-019"] = async t =>
        {
            await t.Fill("P01×3");
            t.Status(await t.AddItem("P01", 3), 422, "MAX_QUANTITY_EXCEEDED");
            await t.CartIs("P01×3");
        },
        ["TC-020"] = t => AddRejected(t, "P99999999", 1, 404, "PRODUCT_NOT_FOUND"),
        ["TC-021"] = t => AddRejected(t, "P01", 1.5, 400, "INVALID_PARAMETER"),
        ["TC-022"] = t => Update(t, "P01", 1, 200, null, "P01×1"),
        ["TC-023"] = t => Update(t, "P01", 5, 200, null, "P01×5"),
        ["TC-024"] = t => Update(t, "P01", 0, 422, "INVALID_QUANTITY", "P01×2"),
        ["TC-025"] = t => Update(t, "P01", 6, 422, "MAX_QUANTITY_EXCEEDED", "P01×2"),
        ["TC-026"] = t => Update(t, "P04", 4, 422, "INSUFFICIENT_STOCK", "P04×2"),
        ["TC-027"] = async t =>
        {
            await t.Fill("P01×2, P03×1");
            t.Status(await t.Delete("P01"), 200);
            await t.CartIs("P03×1");
        },
        ["TC-028"] = async t =>
        {
            await t.Fill("P03×1");
            t.Status(await t.Delete("P01"), 404, "CART_ITEM_NOT_FOUND");
            await t.CartIs("P03×1");
        },
        ["TC-029"] = async t =>
        {
            await t.Fill("P01×2");
            await t.Fill("P03×1", "B");
            var r = await t.Cart("B");
            t.Status(r, 200);
            t.Eq("Carrito de B", "P03×1", r.Lines);
        },
        ["TC-030"] = async t =>
        {
            await t.Fill("P01×2");
            await t.Fill("P03×1", "B");
            t.Status(await t.Delete("P01", "B"), 404, "CART_ITEM_NOT_FOUND");
            await t.CartIs("P01×2");
        },
        ["TC-031"] = async t =>
        {
            await t.Fill("P01×2");
            var r = await t.Send("GET", "/cart", user: null);
            t.Status(r, 401, "UNAUTHORIZED");
            t.True("La respuesta no contiene items", !r.Has("items"), "contiene items");
        },
        ["TC-032"] = async t =>
        {
            t.Status(await t.AddItem("P01", 5), 200);
            await t.StockIs("P01", 10);
            t.Status(await t.Delete("P01"), 200, step: "Eliminar");
            await t.StockIs("P01", 10);
        },
        ["TC-091"] = async t =>
        {
            await t.Fill("P01×2");
            await t.Fill("P03×1", "B");
            t.Status(await t.Patch("P01", 5, "B"), 404, "CART_ITEM_NOT_FOUND");
            await t.CartIs("P01×2");
        },
        ["TC-116"] = async t =>
        {
            await t.Seed("A", "CONFIRMADO", "2026-12-01T10:00:00-05:00", "P01", 5);
            await t.Product("P01", stock: 5);
            t.Status(await t.AddItem("P01", 5), 200, step: "Paso 1");
            var r = await t.Order("590.00", "P01:100.00");
            t.Status(r, 201, step: "Paso 2");
            t.Eq("Productos del pedido", "P01×5", r.Lines);
            t.Eq("Total", "590.00", r["amounts.total"]);
            await t.StockIs("P01", 0);
        },

        // ---------- HU-02B: Importe ----------
        ["TC-033"] = t => Summary(t, "P01×2, P03×1", "240.00", "4.00", "42.48", "0.00", "278.48"),
        ["TC-034"] = t => Summary(t, "", "0.00", "0.00", "0.00", "0.00", "0.00"),
        ["TC-035"] = t => Summary(t, "P13×1", "100.00", "29.00", "12.78", "12.00", "95.78"),
        ["TC-036"] = t => Summary(t, "P14×1", "100.00", "30.00", "12.60", "12.00", "94.60"),
        ["TC-037"] = t => Summary(t, "P15×1", "100.00", "30.00", "12.60", "12.00", "94.60"),
        ["TC-038"] = t => Summary(t, "P01×1, P15×1", "200.00", "31.00", "30.42", "12.00", "211.42"),
        ["TC-039"] = t => Summary(t, "P08×1", "199.99", "0.00", "36.00", "12.00", "247.99"),
        ["TC-040"] = t => Summary(t, "P09×1", "200.00", "0.00", "36.00", "0.00", "236.00"),
        ["TC-041"] = t => Summary(t, "P10×1", "200.01", "0.00", "36.00", "0.00", "236.01"),
        ["TC-042"] = t => Summary(t, "P11×1", "200.00", "20.00", "32.40", "12.00", "224.40"),
        ["TC-043"] = t => Summary(t, "P16×1", "20.25", "0.00", "3.65", "12.00", "35.90"),
        ["TC-044"] = t => Summary(t, "P22×1", "33.35", "3.34", "5.40", "12.00", "47.41"),
        ["TC-045"] = t => Summary(t, "P17×1, P18×1", "20.10", "2.01", "3.26", "12.00", "33.35"),
        ["TC-046"] = t => Summary(t, "P19×1, P20×1", "20.28", "0.00", "3.65", "12.00", "35.93"),
        ["TC-047"] = async t =>
        {
            await t.Fill("P05×1");
            t.Status(await t.Order("35.59", "P05:19.99"), 422, "MINIMUM_NOT_REACHED", "El importe mínimo de compra es S/ 20.00.");
            await t.OrderCount(0);
        },
        ["TC-048"] = t => OrderAmounts(t, "P06×1", "P06:20.00", "20.00", "0.00", "3.60", "12.00", "35.60"),
        ["TC-049"] = t => OrderAmounts(t, "P07×1", "P07:20.01", "20.01", "0.00", "3.60", "12.00", "35.61"),
        ["TC-050"] = t => OrderAmounts(t, "P12×1", "P12:20.00", "20.00", "6.00", "2.52", "12.00", "28.52"),
        ["TC-105"] = async t =>
        {
            await t.Product("P01", price: 100.04m, discount: 10);
            await t.Product("P08", price: 109.96m, discount: 0);
            await Summary(t, "P01×1, P08×1", "210.00", "10.00", "36.00", "0.00", "236.00");
        },
        ["TC-106"] = async t =>
        {
            await t.Product("P22", discount: 31);
            await Summary(t, "P22×1", "33.35", "10.01", "4.20", "12.00", "39.54");
        },
        ["TC-051"] = async t =>
        {
            await PriceChange(t, 120m, "120.00", "153.60");
            await t.CartIs("P01×1");
            await t.StockIs("P01", 10);
        },
        ["TC-052"] = t => PriceChange(t, 80m, "80.00", "106.40"),

        // ---------- HU-03: Pedidos ----------
        ["TC-053"] = async t =>
        {
            t.Status(await t.Order("0.00", ""), 422, "EMPTY_CART", "El carrito no contiene productos.");
            await t.OrderCount(0);
        },
        ["TC-054"] = async t =>
        {
            await t.Fill("P01×1");
            await t.Product("P01", price: 120m);
            t.Status(await t.Order("130.00", "P01:100.00"), 409, "PRICE_CHANGED", step: "Paso 1");
            t.Eq("Paso 2: total", "153.60", (await t.Summary())["total"]);
            var r = await t.Order("153.60", "P01:120.00");
            t.Status(r, 201, step: "Paso 3");
            t.Eq("Paso 3: total", "153.60", r["amounts.total"]);
        },
        ["TC-055"] = async t =>
        {
            await t.Fill("P04×3");
            var r = await t.Order("189.00", "P04:50.00");
            t.Status(r, 201);
            t.Eq("Estado", "PENDIENTE", r["status"]);
            var p = await t.GetProduct("P04");
            t.Eq("Stock de P04", 0, p["stock"]);
            t.Eq("Disponibilidad de P04", "AGOTADO", p["availability"]);
        },
        ["TC-056"] = async t =>
        {
            await t.Fill("P01×1, P04×3");
            await t.Product("P04", stock: 2);
            t.Status(await t.Order("295.00", "P01:100.00, P04:50.00"), 409, "INSUFFICIENT_STOCK");
            await t.StockIs("P01", 10);
            await t.StockIs("P04", 2);
            await t.CartIs("P01×1, P04×3");
        },
        ["TC-057"] = t => Rounds(t, async () =>
        {
            await t.Fill("P21×1");
            await t.Fill("P21×1", "B");
            var r = await Task.WhenAll(t.Order("82.80", "P21:60.00", key: "K-A01"), t.Order("82.80", "P21:60.00", key: "K-B01", user: "B"));
            t.Eq("Códigos HTTP", "201, 409", string.Join(", ", r.Select(x => x.Status).Order()));
            t.Eq("code del rechazo", "INSUFFICIENT_STOCK", r.FirstOrDefault(x => x.Status == 409)?["code"]);
            await t.StockIs("P21", 0);
        }),
        ["TC-058"] = async t =>
        {
            await t.Fill("P01×2, P03×1");
            var r = await t.Order("278.48", "P01:100.00, P03:40.00");
            t.Status(r, 201);
            t.True("El id es un UUID", Guid.TryParseExact(r["id"], "D", out _), r["id"] ?? "ausente");
            t.Eq("Estado", "PENDIENTE", r["status"]);
            t.Eq("Productos", "P01×2, P03×1", r.Lines);
            t.AmountsAre(r, "240.00", "4.00", "42.48", "0.00", "278.48", "amounts.");
        },
        ["TC-059"] = async t =>
        {
            await t.Fill("P01×2, P03×1");
            t.Status(await t.Order("278.48", "P01:100.00, P03:40.00"), 201);
            await t.StockIs("P01", 8);
            await t.StockIs("P03", 4);
            await t.CartIs("");
        },
        ["TC-060"] = async t =>
        {
            await t.Fill("P01×1");
            var a = await t.Order("130.00", "P01:100.00", key: "K-001");
            var b = await t.Order("130.00", "P01:100.00", key: "K-001");
            t.Status(a, 201, step: "Paso 1");
            t.Status(b, 200, step: "Paso 2");
            t.Eq("Mismo id", a["id"], b["id"]);
            await t.OrderCount(1);
            await t.StockIs("P01", 9);
        },
        ["TC-061"] = t => Rounds(t, async () =>
        {
            await t.Fill("P01×1");
            var r = await Task.WhenAll(t.Order("130.00", "P01:100.00", key: "K-002"), t.Order("130.00", "P01:100.00", key: "K-002"));
            t.Eq("Códigos HTTP", "200, 201", string.Join(", ", r.Select(x => x.Status).Order()));
            t.True("Mismo id", r[0]["id"] is not null && r[0]["id"] == r[1]["id"], $"{r[0]["id"]} y {r[1]["id"]}");
            await t.OrderCount(1);
            await t.StockIs("P01", 9);
        }),
        ["TC-062"] = async t =>
        {
            await t.Fill("P01×1");
            t.Status(await t.Send("POST", "/orders", new { expectedPrices = Ctx.Prices("P01:100.00"), expectedTotal = "130.00", shippingAddress = Ctx.D1 }), 400, "INVALID_PARAMETER");
            await t.OrderCount(0);
        },
        ["TC-063"] = async t =>
        {
            await t.Fill("P01×2");
            await t.Fault(true);
            t.Status(await t.Order("236.00", "P01:100.00"), 500, "INTERNAL_ERROR");
            await t.Fault(false);
            await t.OrderCount(0);
            await t.StockIs("P01", 10);
            await t.CartIs("P01×2");
        },
        ["TC-064"] = async t =>
        {
            var id = await CreateP01(t, 1);
            var r = await t.Detail(id);
            t.Status(r, 200);
            t.Eq("id", id, r["id"]);
            t.Eq("Productos", "P01×1", r.Lines);
            t.Eq("Total", "130.00", r["amounts.total"]);
            t.Eq("Estado", "PENDIENTE", r["status"]);
        },
        ["TC-065"] = async t =>
        {
            var id = await t.Seed("B", "CONFIRMADO", "2026-12-05T10:00:00-05:00");
            var r = await t.Detail(id);
            t.Status(r, 404, "ORDER_NOT_FOUND", "El pedido no fue encontrado.");
            t.True("No muestra datos de O2", !r.Raw.Contains(id) && !r.Has("items") && !r.Has("customer"), r.Raw);
        },
        ["TC-066"] = async t => t.Status(await t.Detail(Missing), 404, "ORDER_NOT_FOUND", "El pedido no fue encontrado."),
        ["TC-067"] = async t =>
        {
            var id = await CreateP01(t, 1);
            var r = await t.Send("GET", $"/orders/{id}", user: null);
            t.Status(r, 401, "UNAUTHORIZED");
            t.True("No muestra datos de O1", !r.Raw.Contains(id) && !r.Has("items"), r.Raw);
        },
        ["TC-068"] = async t => { var id = await CreateP01(t, 2); await t.Advance(29, 59); await StateIs(t, id, "PENDIENTE", 8); },
        ["TC-069"] = async t => { var id = await CreateP01(t, 2); await t.Advance(30); await StateIs(t, id, "CANCELADO", 10); },
        ["TC-070"] = async t =>
        {
            var id = await CreateP01(t, 2);
            await t.Advance(30, 1);
            await t.Expire();
            await t.Expire();
            await StateIs(t, id, "CANCELADO", 10);
        },
        ["TC-071"] = async t =>
        {
            await t.SetClock("2026-12-15T10:00:00-05:00");
            var id = await t.Seed("A", "CONFIRMADO", "2026-12-15T10:00:00-05:00", "P01", 2);
            await t.Product("P01", stock: 8);
            await t.Advance(30, 1);
            await t.Expire();
            await StateIs(t, id, "CONFIRMADO", 8);
        },
        ["TC-072"] = async t =>
        {
            await t.Fill("P01×2");
            var r = await t.Order("236.00", "P01:100.00");
            t.Status(r, 201, step: "Paso 1");
            await t.Advance(30);
            t.Eq("Paso 3: estado", "CANCELADO", (await t.Detail(r["id"]))["status"]);
            await t.CartIs("");
        },
        ["TC-083"] = async t =>
        {
            var id = await CreateP01(t, 1, "K-003");
            await t.Fill("P01×2");
            t.Status(await t.Order("236.00", "P01:100.00", key: "K-003"), 409, "IDEMPOTENCY_KEY_REUSED", "Esta solicitud ya se usó con otros datos. Genera una nueva.");
            t.Eq("Historial", id, (await t.Orders()).Ids());
            await t.StockIs("P01", 9);
            await t.CartIs("P01×2");
        },
        ["TC-092"] = async t =>
        {
            await t.Fill("P01×1, P09×1");
            t.Eq("Precondición: total visto", "354.00", (await t.Summary())["total"]);
            await t.Product("P01", price: 110m);
            await t.Product("P09", price: 190m);
            var r = await t.Order("354.00", "P01:100.00, P09:200.00");
            t.Status(r, 409, "PRICE_CHANGED");
            t.Eq("Precios vigentes", "P01:110.00, P09:190.00", Vigentes(r));
            t.Eq("Total actualizado", "354.00", r["amounts.total"]);
            await t.OrderCount(0);
            await t.CartIs("P01×1, P09×1");
        },
        ["TC-093"] = async t =>
        {
            await t.Fill("P03×1");
            t.Eq("Precondición: total visto", "54.48", (await t.Summary())["total"]);
            await t.Product("P03", discount: 0);
            var r = await t.Order("54.48", "P03:40.00");
            t.Status(r, 409, "PRICE_CHANGED");
            t.Eq("Precios vigentes", "P03:40.00", Vigentes(r));
            t.Eq("Total actualizado", "59.20", r["amounts.total"]);
            await t.OrderCount(0);
        },
        ["TC-094"] = async t =>
        {
            await t.Fill("P01×1");
            t.Status(await t.Send("POST", "/orders", new { expectedTotal = "130.00", shippingAddress = Ctx.D1 }, key: Ctx.NewKey()), 400, "INVALID_PARAMETER");
            await t.OrderCount(0);
        },
        ["TC-095"] = t => AddressSaved(t, "Av. Larco 123", "Miraflores", "987654321"),
        ["TC-096"] = async t =>
        {
            await t.Fill("P01×1");
            t.Status(await t.Send("POST", "/orders", new { expectedPrices = Ctx.Prices("P01:100.00"), expectedTotal = "130.00" }, key: Ctx.NewKey()), 400, "INVALID_PARAMETER");
            await t.OrderCount(0);
            await t.StockIs("P01", 10);
        },
        ["TC-097"] = t => AddressRejected(t, "", "Miraflores", "987654321"),
        ["TC-098"] = t => AddressRejected(t, "Av. Larco 123", "", "987654321"),
        ["TC-099"] = t => AddressRejected(t, "Av. Larco 123", "Miraflores", "98765432"),
        ["TC-100"] = t => AddressRejected(t, "Av. Larco 123", "Miraflores", "9876543210"),
        ["TC-101"] = t => AddressRejected(t, "Av. Larco 123", "Miraflores", "887654321"),
        ["TC-102"] = t => AddressSaved(t, new string('A', 150), "Miraflores", "987654321"),
        ["TC-103"] = t => AddressRejected(t, new string('A', 151), "Miraflores", "987654321"),
        ["TC-104"] = async t =>
        {
            var id = await CreateP01(t, 1, "K-004");
            t.Status(await t.Order("130.00", "P01:100.00", Ctx.D2, "K-004"), 409, "IDEMPOTENCY_KEY_REUSED");
            t.Eq("Historial", id, (await t.Orders()).Ids());
            var d = await t.Detail(id);
            t.Eq("Dirección de O1", "Av. Larco 123, Miraflores, 987654321", $"{d["shippingAddress.addressLine"]}, {d["shippingAddress.district"]}, {d["shippingAddress.phone"]}");
        },
        ["TC-107"] = async t =>
        {
            await t.Fill("P01×1");
            await t.Product("P01", price: 120m);
            t.Status(await t.Order("130.00", "P01:100.00", key: "K-005"), 409, "PRICE_CHANGED", step: "Paso 1");
            var r = await t.Order("153.60", "P01:120.00", key: "K-005");
            t.Status(r, 201, step: "Paso 2");
            t.Eq("Paso 2: total", "153.60", r["amounts.total"]);
            await t.OrderCount(1);
        },
        ["TC-108"] = async t =>
        {
            await t.Fill("P01×2");
            await t.Fault(true);
            t.Status(await t.Order("236.00", "P01:100.00", key: "K-006"), 500, "INTERNAL_ERROR", step: "Paso 1");
            await t.Fault(false);
            t.Status(await t.Order("236.00", "P01:100.00", key: "K-006"), 201, step: "Paso 3");
            await t.OrderCount(1);
            await t.StockIs("P01", 8);
        },
        ["TC-109"] = async t =>
        {
            await t.Fill("P01×1");
            await t.Fill("P06×1", "B");
            var a = await t.Order("130.00", "P01:100.00", key: "K-007");
            var b = await t.Order("35.60", "P06:20.00", key: "K-007", user: "B");
            t.Status(a, 201, step: "Paso 1");
            t.Status(b, 201, step: "Paso 2");
            t.True("Los ids son distintos", a["id"] != b["id"], a["id"] ?? "ausente");
            t.Eq("Historial de A", a["id"], (await t.Orders()).Ids());
            t.Eq("Historial de B", b["id"], (await t.Orders("B")).Ids());
        },
        ["TC-110"] = async t =>
        {
            t.Status(await t.AddItem("P01", 1, key: "K-008"), 200, step: "Paso 1");
            var r = await t.Order("130.00", "P01:100.00", key: "K-008");
            t.Status(r, 201, step: "Paso 2");
            t.Eq("Total", "130.00", r["amounts.total"]);
        },
        ["TC-111"] = async t =>
        {
            await t.Fill("P04×3");
            t.Eq("Precondición: total visto", "189.00", (await t.Summary())["total"]);
            await t.Product("P04", price: 60m, stock: 2);
            var r = await t.Order("189.00", "P04:50.00");
            t.Status(r, 409, "PRICE_CHANGED", step: "Paso 1");
            t.Eq("Paso 1: precios vigentes", "P04:60.00", Vigentes(r));
            t.Eq("Paso 1: total actualizado", "224.40", r["amounts.total"]);
            t.Status(await t.Order("224.40", "P04:60.00"), 409, "INSUFFICIENT_STOCK", step: "Paso 2");
            await t.OrderCount(0);
        },
        ["TC-112"] = async t =>
        {
            var id = await CreateP01(t, 1);
            await t.Fill("P06×1");
            var r = await t.Order("35.60", "P06:20.00");
            t.Status(r, 409, "PENDING_ORDER_EXISTS", "Ya tienes un pedido pendiente.");
            t.Eq("orderId", id, r["orderId"]);
            t.Eq("Historial", id, (await t.Orders()).Ids());
            await t.StockIs("P06", 10);
            await t.CartIs("P06×1");
        },
        ["TC-113"] = async t =>
        {
            var id = await CreateP01(t, 1);
            await t.Fill("P06×1");
            await t.Advance(30);
            t.Eq("Estado de O1", "CANCELADO", (await t.Detail(id))["status"]);
            await NewP06Order(t);
        },
        ["TC-114"] = async t =>
        {
            await t.Seed("A", "CONFIRMADO", "2026-12-05T10:00:00-05:00");
            await t.Fill("P06×1");
            await NewP06Order(t);
        },
        ["TC-115"] = t => Rounds(t, async () =>
        {
            await t.Fill("P01×1");
            var r = await Task.WhenAll(t.Order("130.00", "P01:100.00", key: "K-009"), t.Order("130.00", "P01:100.00", key: "K-010"));
            t.Eq("Códigos HTTP", "201, 409", string.Join(", ", r.Select(x => x.Status).Order()));
            t.Eq("code del rechazo", "PENDING_ORDER_EXISTS", r.FirstOrDefault(x => x.Status == 409)?["code"]);
            await t.OrderCount(1);
            await t.StockIs("P01", 9);
        }),
        ["TC-117"] = t => AddressRejected(t, "Av. Larco 123", "Cayma", "987654321"),
        ["TC-118"] = t => AddressSaved(t, "Av. Larco 123", "Callao", "987654321"),
        ["TC-119"] = t => AddressSaved(t, "Av. Larco 123", "Jesús María", "987654321"),
        ["TC-120"] = async t =>
        {
            var id = await PaymentStarted(t);
            await t.Advance(0, 2);
            await t.Expire();
            await StateIs(t, id, "PENDIENTE", 8);
        },
        ["TC-121"] = async t =>
        {
            var id = await PaymentStarted(t);
            await t.Advance(1, 1);
            await t.Payment(id, "approve");
            await t.Expire();
            await StateIs(t, id, "CONFIRMADO", 8);
        },
        ["TC-122"] = async t =>
        {
            var id = await PaymentStarted(t);
            await t.Advance(1, 1);
            await t.Payment(id, "reject");
            await StateIs(t, id, "CANCELADO", 10);
        },
        ["TC-123"] = t => AddressRejected(t, "Av. Larco 123", "Huaral", "987654321"),
        ["TC-124"] = async t =>
        {
            var id = await PaymentStarted(t);
            await t.Advance(29, 59);
            await t.Expire();
            await StateIs(t, id, "PENDIENTE", 8);
        },
        ["TC-125"] = async t =>
        {
            var id = await PaymentStarted(t);
            await t.Advance(30);
            await t.Expire();
            await StateIs(t, id, "CANCELADO", 10);
        },

        // ---------- HU-04: Historial ----------
        ["TC-073"] = async t =>
        {
            var o1 = await t.Seed("A", "CONFIRMADO", "2026-12-05T10:00:00-05:00");
            var o4 = await t.Seed("B", "CONFIRMADO", "2026-12-06T10:00:00-05:00");
            var a = await t.Orders();
            var b = await t.Orders("B");
            t.Status(a, 200, step: "Cliente A");
            t.Status(b, 200, step: "Cliente B");
            t.Eq("Historial de A", o1, a.Ids());
            t.Eq("Historial de B", o4, b.Ids());
        },
        ["TC-074"] = async t =>
        {
            var o = await ThreeOrders(t);
            var r = await t.Orders(query: "?page=1");
            t.Status(r, 200);
            t.Eq("totalItems", 3, r["totalItems"]);
            foreach (var (id, status) in o.Zip(["CANCELADO", "CONFIRMADO", "PENDIENTE"]))
                t.Eq($"Estado del pedido {status}", status, r.Items.FirstOrDefault(i => i["id"]!.ToString() == id)?["status"]);
        },
        ["TC-075"] = async t =>
        {
            await t.SetClock("2026-12-10T10:30:00-05:00");
            var id = await CreateP01(t, 1);
            var r = await t.Orders(query: "?page=1");
            t.Status(r, 200);
            t.Eq("id", id, r["items.0.id"]);
            t.Eq("createdAt", DateTimeOffset.Parse("2026-12-10T10:30:00-05:00").UtcDateTime, DateTimeOffset.TryParse(r["items.0.createdAt"], out var d) ? d.UtcDateTime : null);
            t.Eq("Total", "130.00", r["items.0.amounts.total"]);
            t.Eq("Estado", "PENDIENTE", r["items.0.status"]);
        },
        ["TC-076"] = async t =>
        {
            var o = await ThreeOrders(t);
            var r = await t.Orders(query: "?page=1");
            t.Status(r, 200);
            t.Eq("Orden O3, O2, O1", string.Join(", ", Enumerable.Reverse(o)), r.Ids());
        },
        ["TC-077"] = async t =>
        {
            await History(t, 5);
            var r = await t.Orders(query: "?page=1");
            t.Status(r, 200);
            t.Eq("Pedidos mostrados", 5, r.Items.Count);
            t.Eq("totalItems", 5, r["totalItems"]);
            t.Eq("totalPages", 1, r["totalPages"]);
        },
        ["TC-078"] = async t =>
        {
            var o = await History(t, 6);
            var p1 = await t.Orders(query: "?page=1");
            var p2 = await t.Orders(query: "?page=2");
            t.Status(p1, 200, step: "Página 1");
            t.Status(p2, 200, step: "Página 2");
            t.Eq("Página 1: O6 a O2", string.Join(", ", Enumerable.Reverse(o).Take(5)), p1.Ids());
            t.Eq("Página 2: O1", o[0], p2.Ids());
            t.Eq("totalPages", 2, p1["totalPages"]);
        },
        ["TC-079"] = async t =>
        {
            await History(t, 6);
            var r = await t.Orders(query: "?page=3");
            t.Status(r, 200);
            t.Eq("items", "[]", r["items"]);
            t.Eq("totalPages", 2, r["totalPages"]);
        },
        ["TC-080"] = async t => { await History(t, 6); t.Status(await t.Orders(query: "?page=0"), 400, "INVALID_PARAMETER"); },
        ["TC-081"] = async t =>
        {
            var r = await t.Orders(query: "?page=1");
            t.Status(r, 200);
            t.Eq("items", "[]", r["items"]);
            t.Eq("totalItems", 0, r["totalItems"]);
            t.Eq("totalPages", 0, r["totalPages"]);
        },
        ["TC-082"] = async t =>
        {
            await t.Seed("A", "CONFIRMADO", "2026-12-05T10:00:00-05:00");
            var r = await t.Send("GET", "/orders", user: null);
            t.Status(r, 401, "UNAUTHORIZED");
            t.True("La respuesta no contiene items", !r.Has("items"), "contiene items");
        }
    };

    // ---------- Pasos compartidos ----------

    /// <summary>Repite un caso de concurrencia: una sola pareja de solicitudes rara vez llega a coincidir.</summary>
    static async Task Rounds(Ctx t, Func<Task> round)
    {
        for (var i = 0; i < 20; i++)
        {
            await t.Reset();
            await round();
        }
    }

    static async Task InvalidCatalogPage(Ctx t, string page)
    {
        await t.Reset(P(1, 12));
        t.Status(await t.Send("GET", $"/products?page={page}", user: null), 400, "INVALID_PARAMETER");
    }

    static async Task AddOk(Ctx t, string product, int quantity, string cart)
    {
        t.Status(await t.AddItem(product, quantity), 200);
        await t.CartIs(cart);
    }

    static async Task AddRejected(Ctx t, string product, object quantity, int status, string code, string? message = null)
    {
        t.Status(await t.AddItem(product, quantity), status, code, message);
        await t.CartIs("");
    }

    static async Task Update(Ctx t, string product, int quantity, int status, string? code, string cart)
    {
        await t.Fill($"{product}×2");
        t.Status(await t.Patch(product, quantity), status, code);
        await t.CartIs(cart);
    }

    static async Task Summary(Ctx t, string cart, string subtotal, string discount, string igv, string shipping, string total)
    {
        if (cart.Length > 0) await t.Fill(cart);
        var r = await t.Summary();
        t.Status(r, 200);
        t.AmountsAre(r, subtotal, discount, igv, shipping, total);
    }

    static async Task OrderAmounts(Ctx t, string cart, string prices, string subtotal, string discount, string igv, string shipping, string total)
    {
        await t.Fill(cart);
        var r = await t.Order(total, prices);
        t.Status(r, 201);
        t.Eq("Estado", "PENDIENTE", r["status"]);
        t.AmountsAre(r, subtotal, discount, igv, shipping, total, "amounts.");
    }

    static string Vigentes(Resp r) => string.Join(", ", r.Items.Select(i => $"{i["productId"]}:{i["unitPrice"]}"));

    static async Task PriceChange(Ctx t, decimal price, string unitPrice, string total)
    {
        await t.Fill("P01×1");
        t.Eq("Precondición: total visto", "130.00", (await t.Summary())["total"]);
        await t.Product("P01", price: price);
        var r = await t.Order("130.00", "P01:100.00");
        t.Status(r, 409, "PRICE_CHANGED");
        t.Eq("Precios vigentes", $"P01:{unitPrice}", Vigentes(r));
        t.Eq("Total actualizado", total, r["amounts.total"]);
        t.Eq("Total de GET /cart/summary", total, (await t.Summary())["total"]);
        await t.OrderCount(0);
    }

    static async Task<string> CreateP01(Ctx t, int quantity, string? key = null)
    {
        await t.Fill($"P01×{quantity}");
        var r = await t.Order(quantity == 1 ? "130.00" : "236.00", "P01:100.00", key: key);
        t.Eq("Precondición: pedido creado", 201, r.Status);
        await t.StockIs("P01", 10 - quantity);
        return r["id"] ?? throw new BlockedException("No se pudo crear el pedido de la precondición");
    }

    static async Task<string> PaymentStarted(Ctx t)
    {
        var id = await CreateP01(t, 2);
        await t.Advance(29, 59);
        await t.Payment(id, "start");
        return id;
    }

    static async Task StateIs(Ctx t, string id, string status, int stock)
    {
        t.Eq("Estado del pedido", status, (await t.Detail(id))["status"]);
        await t.StockIs("P01", stock);
    }

    static async Task AddressSaved(Ctx t, string line, string district, string phone)
    {
        await t.Fill("P01×1");
        var r = await t.Order("130.00", "P01:100.00", Ctx.Addr(line, district, phone));
        t.Status(r, 201, step: "Paso 1");
        var d = await t.Detail(r["id"]);
        t.Status(d, 200, step: "Paso 2");
        t.Eq("addressLine", line, d["shippingAddress.addressLine"]);
        t.Eq("district", district, d["shippingAddress.district"]);
        t.Eq("phone", phone, d["shippingAddress.phone"]);
    }

    static async Task AddressRejected(Ctx t, string line, string district, string phone)
    {
        await t.Fill("P01×1");
        t.Status(await t.Order("130.00", "P01:100.00", Ctx.Addr(line, district, phone)), 400, "INVALID_PARAMETER");
        await t.OrderCount(0);
        await t.StockIs("P01", 10);
    }

    static async Task NewP06Order(Ctx t)
    {
        var r = await t.Order("35.60", "P06:20.00");
        t.Status(r, 201);
        t.Eq("Estado", "PENDIENTE", r["status"]);
        t.Eq("Total", "35.60", r["amounts.total"]);
    }

    static async Task<string[]> ThreeOrders(Ctx t)
    {
        await t.SetClock("2026-12-10T10:30:00-05:00");
        return
        [
            await t.Seed("A", "CANCELADO", "2026-12-01T10:00:00-05:00"),
            await t.Seed("A", "CONFIRMADO", "2026-12-05T10:00:00-05:00"),
            await t.Seed("A", "PENDIENTE", "2026-12-10T10:30:00-05:00")
        ];
    }

    static async Task<List<string>> History(Ctx t, int count)
    {
        var ids = new List<string>();
        for (var i = 1; i <= count; i++) ids.Add(await t.Seed("A", "CONFIRMADO", $"2026-12-{i:00}T10:00:00-05:00"));
        return ids;
    }
}
