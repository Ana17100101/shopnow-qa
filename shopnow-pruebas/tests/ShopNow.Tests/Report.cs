using System.Globalization;
using System.Text;
using System.Text.Json;

namespace ShopNow.Tests;

/// <summary>Genera reporte_ejecucion_casos.md a partir de los resultados guardados.</summary>
public static class Report
{
    public static string Cell(string s) => s.Replace("|", "\\|").Replace("\r", "").Replace("\n", " ");
    static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    static T? Read<T>(string path) => File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), Util.Json) : default;

    public static void Write(string output)
    {
        var run = Read<RunResult>(Path.Combine(output, "resultados.json"));
        var load = Read<LoadResult>(Path.Combine(output, "evidencias", "PERF-01", "resultado.json"));
        if (run is null) return;

        var c = run.Cases;
        int Count(string status, string? level = null) => c.Count(x => x.Status == status && (level is null || x.Level == level));
        int Total(string level) => c.Count(x => x.Level == level);
        bool p1 = Count("PASSED", "P1") == Total("P1");
        bool p2 = Count("BLOCKED", "P2") == 0 && Count("FAILED", "P2") <= Total("P2") * 0.1;
        static string Met(bool ok) => ok ? "Cumplido en la API local" : "**No cumplido**";
        var m = new StringBuilder();
        void L(string s = "") => m.AppendLine(s);

        L("# Reporte de ejecución de casos: ShopNow");
        L();
        L("> **Alcance:** se probó una API local creada a partir del contrato, no el desarrollo real de ShopNow. Los resultados validan el contrato, las reglas y las propias pruebas. No demuestran que el sistema real funcione.");
        L();
        L("## 1. Resumen ejecutivo");
        L();
        L("| Dato | Valor |\n|---|---|");
        L($"| Fecha | {run.Date} |");
        L($"| Entorno | {run.Environment} |");
        L($"| Casos ejecutados | {c.Count} |");
        L($"| Passed | {Count("PASSED")} |");
        L($"| Failed | {Count("FAILED")} |");
        L($"| Blocked | {Count("BLOCKED")} |");
        L($"| Porcentaje de éxito | {N(Math.Round(100.0 * Count("PASSED") / c.Count, 1))}% |");
        L($"| Hipótesis exploratorias | {run.Hypotheses.Count(h => h.Status == "PASSED")} de {run.Hypotheses.Count} sin fallos |");
        L($"| PERF-01 | {(load is null ? "No ejecutada" : load.Passed ? "Cumple en este equipo" : "No cumple")} |");
        L($"| Duración de los casos y las hipótesis | {N(run.Seconds)} segundos |");
        L();
        L("### Dictamen: NO-GO para producción");
        L();
        L("Faltan condiciones que esta ejecución no puede cubrir. Criterios de `Estrategia de riesgo - ShopNow.md`:");
        L();
        L("| Criterio | Estado |\n|---|---|");
        L($"| 100% de los casos P1 aprobados | {Met(p1)} |");
        L($"| 100% de los casos P2 ejecutados y como máximo 10% de fallos | {Met(p2)} |");
        L($"| PERF-01 dentro de los límites | {(load is null ? "Pendiente" : Met(load.Passed))} |");
        L("| Pruebas sobre el desarrollo real | **Pendiente** |");
        L("| Contabilidad y Legal confirman IGV, precios y envío | **Pendiente** |");
        L("| El Product Owner acepta por escrito los casos P3 y P4 fallidos o no ejecutados | " + (c.Any(x => x.Level is "P3" or "P4" && x.Status != "PASSED") ? "**Pendiente**" : "No aplica a esta ejecución: no hay ninguno") + " |");
        L();
        L("### Resultado por prioridad");
        L();
        L("| Prioridad | Casos | Passed | Failed | Blocked |\n|---|---|---|---|---|");
        foreach (var p in new[] { "P1", "P2", "P3", "P4" }) L($"| {p} | {Total(p)} | {Count("PASSED", p)} | {Count("FAILED", p)} | {Count("BLOCKED", p)} |");
        L();

        L("## 2. Detalle por caso");
        L();
        L("En orden de riesgo. Cada respuesta también se comparó con el contrato v1.6.0: códigos HTTP, campos, tipos y formatos.");
        L();
        L("| ID | Título | Prioridad | Estado | Resultado esperado | Resultado obtenido | Evidencia |\n|---|---|---|---|---|---|---|");
        foreach (var x in c) L(Row(x, x.Level));
        L();

        L("## 3. Defectos encontrados");
        L();
        var failed = c.Concat(run.Hypotheses).Where(x => x.Status == "FAILED").ToList();
        if (failed.Count == 0) L("No quedan casos `FAILED` en la API local. Como la API se creó para cumplir el contrato, este resultado no anticipa los defectos del desarrollo real.");
        foreach (var x in failed)
        {
            L($"### {x.Id}: {x.Title}");
            L($"- **Severidad:** {x.Level switch { "P1" => "Crítica", "P2" => "Alta", "P3" => "Media", "P4" => "Baja", _ => "Por evaluar" }}");
            L($"- **Reproducción:** solicitudes en orden en `{x.Evidence}request_response.json`");
            foreach (var f in x.Failures) L($"- {f}");
            L("- **Causa raíz:** por investigar");
            L();
        }
        L();

        L("## 4. Vacíos del contrato");
        L();
        L("Surgieron al construir la API. No son fallos de los casos: son decisiones que el documento no define.");
        L();
        L("| ID | Vacío | Qué hace la API local | Quién decide |\n|---|---|---|---|");
        L("| DUDA-01 | `POST /cart/items` exige `Idempotency-Key`, pero no define la respuesta si la clave se repite con otros datos. El contrato no incluye un 409 para esta operación | Responde 409 `IDEMPOTENCY_KEY_REUSED`, igual que en pedidos | Tech Lead |");
        L("| DUDA-02 | No se define el orden entre el mínimo de S/ 20.00 y el cambio de precio, si ocurren a la vez | Informa primero el mínimo | Product Owner |");
        L("| DUDA-03 | No se define qué ocurre si el carrito incluye un producto que el cliente no envió en `expectedPrices` por haberlo agregado desde otro dispositivo. El contrato pide un 400 genérico, que no explica el cambio | Responde 400 `INVALID_PARAMETER`, como indica el contrato | Product Owner |");
        L("| DUDA-04 | No hay una operación para que el módulo de pagos informe que un pago se inició, se aprobó o se rechazó | Usa controles de prueba fuera del contrato | Tech Lead y equipo de pagos |");
        L("| DUDA-05 | `P1` y `P01` cumplen el formato, pero no se define si son el mismo producto | Los trata como distintos | Tech Lead |");
        L();

        L("## 5. Hipótesis exploratorias");
        L();
        L("Se automatizaron los experimentos de `Sesiones exploratorias - ShopNow.md`. Las sesiones guiadas por una persona siguen pendientes.");
        L();
        L("| ID | Hipótesis | Estado | Resultado correcto | Resultado obtenido | Evidencia |\n|---|---|---|---|---|---|");
        foreach (var x in run.Hypotheses) L($"| {x.Id} | {Cell(x.Title)} | {x.Status} | {Cell(x.Expected)} | {Cell(x.Obtained)} | [{x.Evidence}]({x.Evidence}) |");
        L();

        L("## 6. Rendimiento: PERF-01");
        L();
        if (load is null) L("No ejecutada.");
        else
        {
            L($"**{(load.Passed ? "PASSED" : "FAILED")}.** {load.Users} usuarios durante {load.DurationSeconds / 60.0:0.#} minutos, tras {load.RampSeconds} segundos de subida no medidos. Se enviaron {load.Requests} solicitudes ({N(load.RequestsPerSecond)} por segundo) con {N(load.ErrorRate)}% de errores. Fecha: {load.Date}.");
            L();
            L("| Operación | Solicitudes | Errores | p50 (ms) | p95 (ms) | p99 (ms) | Máximo (ms) |\n|---|---|---|---|---|---|---|");
            foreach (var r in load.Rows) L($"| `{r.Operation}` | {r.Requests} | {r.Errors} | {N(r.P50)} | {N(r.P95)} | {N(r.P99)} | {N(r.Max)} |");
            L();
            foreach (var (e, n) in load.ErrorDetail) L($"- {e}: {n}");
            L("**Límite de esta medición:** la API guarda los datos en memoria y corre en el mismo equipo que los usuarios simulados, sin red ni base de datos. Los tiempos no son comparables con los del sistema real; hay que repetir la prueba en su ambiente. La pausa de 0,5 a 1,5 segundos entre acciones es un supuesto, porque el documento no la define.");
        }
        L();

        L("## 7. Condiciones de la ejecución");
        L();
        L("- **Reloj:** está detenido en cada caso y solo avanza cuando la prueba lo indica. Así se comprueban los límites de 29:59 y 30:00 sin esperar.");
        L("- **Pagos:** se simula su inicio, aprobación y rechazo. TC-120 a TC-122, TC-124 y TC-125 deben repetirse con el módulo de pagos real.");
        L("- **Fallo de base de datos:** se simula en memoria. TC-063 y TC-108 deben repetirse con la base de datos real.");
        L("- **Concurrencia:** las solicitudes se envían en paralelo, pero la API las procesa una a una con un candado. La concurrencia real depende de la base de datos que use Desarrollo.");
        L("- **Rondas:** TC-057, TC-061 y TC-115 se repiten 20 veces, porque una sola pareja de solicitudes rara vez coincide en el tiempo.");
        L("- **Capacidad de detección:** el 2026-12-16 se introdujeron 24 errores, uno por uno, en una copia de la API: redondeo, envío, tope de descuento, vencimiento, stock, acceso, claves y concurrencia. Las pruebas detectaron los 24. La firma alterada del token solo la detecta HYP-21; ningún caso formal la cubre.");
        L("- **Datos:** clientes, direcciones y teléfonos son ficticios. Los tokens aparecen como `Bearer ***`.");
        File.WriteAllText(Path.Combine(output, "reporte_ejecucion_casos.md"), m.ToString());
    }

    static string Row(CaseResult x, string level) =>
        $"| {x.Id} | {Cell(x.Title)} | {level} | {x.Status} | {Cell(x.Expected)} | {Cell(x.Obtained)} | [{x.Evidence}]({x.Evidence}) |";
}
