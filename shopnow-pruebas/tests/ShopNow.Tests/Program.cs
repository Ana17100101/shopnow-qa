using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ShopNow.Tests;

public sealed record CaseInfo(string Id, string Title, string Trace, string Level, string Risk, int Order, string Steps, string Input, string Expected);
public sealed record CaseResult(string Id, string Title, string Trace, string Level, string Risk, string Status, double Ms, string Expected, string Obtained, string Evidence, List<string> Failures);
public sealed record RunResult(string Date, string Environment, double Seconds, List<CaseResult> Cases, List<CaseResult> Hypotheses);

static class Program
{
    static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string? Arg(string name) => Array.IndexOf(args, name) is >= 0 and var i && i + 1 < args.Length ? args[i + 1] : null;
        var root = Path.GetFullPath(typeof(Program).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a => a.Key == "Root").Value!);
        var output = Arg("--out") ?? Path.Combine(root, "resultados_qa");
        var external = Arg("--url");
        Directory.CreateDirectory(output);

        if (args.Contains("--report")) { Report.Write(output); return 0; }

        using var api = external is null ? await ApiProcess.Start() : null;
        var url = (external ?? api!.Url).TrimEnd('/');
        var environment = external is null ? "API local de ShopNow (.NET 8), creada a partir del contrato v1.6.0" : new Uri(external).GetLeftPart(UriPartial.Authority);

        if (args.Contains("--perf"))
        {
            int Number(string name, int value) => int.TryParse(Arg(name), out var n) ? n : value;
            var load = await Load.Run(url, Number("--users", 50), Number("--ramp", 60), Number("--duration", 600));
            var folder = Directory.CreateDirectory(Path.Combine(output, "evidencias", "PERF-01")).FullName;
            File.WriteAllText(Path.Combine(folder, "resultado.json"), JsonSerializer.Serialize(load, Util.Pretty));
            foreach (var r in load.Rows) Console.WriteLine($"{r.Operation,-28} {r.Requests,7} solicitudes  {r.Errors,4} errores  p95 {r.P95} ms");
            Console.WriteLine($"PERF-01: {(load.Passed ? "PASSED" : "FAILED")} ({load.Requests} solicitudes, {load.ErrorRate}% de errores)");
            Report.Write(output);
            return load.Passed ? 0 : 1;
        }

        var cases = ReadCases(root);
        // Cada caso documentado debe tener su prueba, y al revés.
        var mismatch = cases.Select(c => c.Id).Except(Cases.All.Keys).Concat(Cases.All.Keys.Except(cases.Select(c => c.Id))).ToList();
        if (mismatch.Count > 0) { Console.Error.WriteLine("Casos sin correspondencia: " + string.Join(", ", mismatch)); return 2; }

        var only = Arg("--only")?.Split(',').ToHashSet();
        var evidence = Path.Combine(output, "evidencias");

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        var watch = Stopwatch.StartNew();
        var results = new List<CaseResult>();
        foreach (var c in cases.Where(c => only is null || only.Contains(c.Id)))
            results.Add(await Execute(c, Cases.All[c.Id], http, url, evidence));
        var hypotheses = new List<CaseResult>();
        foreach (var (id, h) in Hypotheses.All.Where(h => only is null || only.Contains(h.Key)))
            hypotheses.Add(await Execute(new(id, h.Title, "Sesiones exploratorias", "-", "-", 0, "", "", h.Expected), h.Run, http, url, evidence));

        foreach (var (name, list) in new[] { ("Casos", results), ("Hipótesis", hypotheses) })
            Console.WriteLine($"{name}: {list.Count} ejecutados. " + string.Join(", ", list.GroupBy(r => r.Status).Select(g => $"{g.Key} {g.Count()}")));
        if (only is null)
        {
            var run = new RunResult(DateTime.Now.ToString("yyyy-MM-dd HH:mm"), environment, Math.Round(watch.Elapsed.TotalSeconds, 1), results, hypotheses);
            File.WriteAllText(Path.Combine(output, "resultados.json"), JsonSerializer.Serialize(run, Util.Pretty));
            Report.Write(output);
        }
        return results.Concat(hypotheses).All(r => r.Status == "PASSED") ? 0 : 1;
    }

    static List<CaseInfo> ReadCases(string root)
    {
        var rows = Csv(Path.Combine(root, "Casos de prueba - ShopNow.csv")).ToDictionary(r => r["ID"]);
        return Csv(Path.Combine(root, "Casos priorizados - ShopNow.csv"))
            .Select(p => new CaseInfo(p["ID"], p["Título"], p["Trazabilidad"], p["Nivel"], p["Riesgo"], int.Parse(p["Orden"]), rows[p["ID"]]["Pasos"], rows[p["ID"]]["Datos de Entrada"], rows[p["ID"]]["Resultado Esperado"]))
            .OrderBy(c => c.Order).ThenBy(c => c.Id).ToList();
    }

    static List<Dictionary<string, string>> Csv(string path)
    {
        var rows = new List<List<string>> { new() };
        // Cada campo va entre comillas y puede contener comas y saltos de línea.
        foreach (Match m in Regex.Matches(File.ReadAllText(path), "\"((?:[^\"]|\"\")*)\"(,|\r?\n|$)"))
        {
            rows[^1].Add(m.Groups[1].Value.Replace("\"\"", "\""));
            if (m.Groups[2].Value != ",") rows.Add([]);
        }
        return rows.Skip(1).Where(r => r.Count > 0).Select(r => rows[0].Zip(r).ToDictionary(x => x.First, x => x.Second)).ToList();
    }

    static async Task<CaseResult> Execute(CaseInfo c, Func<Ctx, Task> run, HttpClient http, string url, string evidence)
    {
        var t = new Ctx(http, url);
        var watch = Stopwatch.StartNew();
        string? blocked = null;
        try
        {
            await t.Reset();
            await run(t);
        }
        catch (BlockedException e) { blocked = e.Message; }
        catch (Exception e) { t.True("La prueba termina sin errores", false, $"{e.GetType().Name}: {e.Message}"); }
        watch.Stop();

        var failures = t.Checks.Where(k => !k.Ok).Select(k => $"{k.Description}: esperado {k.Expected}; obtenido {k.Actual}").ToList();
        var status = failures.Count > 0 ? "FAILED" : blocked is not null || t.Checks.Count == 0 ? "BLOCKED" : "PASSED";
        if (blocked is not null) t.Log.Add("BLOCKED: " + blocked);
        var contract = t.Exchanges.Where(x => x.Kind == "contrato").ToList();
        // Con muchas solicitudes se muestran las últimas; la evidencia las contiene todas.
        var steps = contract.TakeLast(6).Select(x => $"{x.Method} {Regex.Replace(x.Url[3..], "[0-9a-f]{8}-[0-9a-f-]{27}", "{id}")} → {x.Status}{(x.ResponseBody is System.Text.Json.Nodes.JsonObject o && o["code"] is { } code ? " " + code : "")}");
        var obtained = blocked ?? (contract.Count > 6 ? "… " : "") + string.Join("; ", steps) + $". {t.Checks.Count - failures.Count} de {t.Checks.Count} comprobaciones correctas";
        if (failures.Count > 0) obtained += ". " + string.Join("; ", failures);

        var folder = Directory.CreateDirectory(Path.Combine(evidence, c.Id)).FullName;
        File.WriteAllText(Path.Combine(folder, "request_response.json"), JsonSerializer.Serialize(t.Exchanges, Util.Pretty));
        File.WriteAllLines(Path.Combine(folder, "consola_logs.txt"), t.Log);
        var md = new StringBuilder().AppendLine($"# {c.Id}: {c.Title}\n").AppendLine($"- **Estado:** {status}").AppendLine($"- **Trazabilidad:** {c.Trace}");
        if (c.Level != "-") md.AppendLine($"- **Riesgo:** {c.Risk} ({c.Level})");
        md.AppendLine($"- **Tiempo:** {watch.Elapsed.TotalMilliseconds:0} ms");
        if (c.Steps.Length > 0) md.AppendLine($"- **Pasos:** {Regex.Replace(c.Steps, @"\s+", " ")}").AppendLine($"- **Datos de entrada:** {Regex.Replace(c.Input, @"\s+", " ")}");
        md.AppendLine($"- **Resultado esperado:** {Regex.Replace(c.Expected, @"\s+", " ")}").AppendLine($"- **Resultado obtenido:** {obtained}");
        md.AppendLine("\n| Comprobación | Esperado | Obtenido | Resultado |\n|---|---|---|---|");
        foreach (var k in t.Checks) md.AppendLine($"| {Report.Cell(k.Description)} | {Report.Cell(k.Expected)} | {Report.Cell(k.Actual)} | {(k.Ok ? "Correcto" : "**Falla**")} |");
        File.WriteAllText(Path.Combine(folder, "captura_o_resumen.md"), md.ToString());

        if (status != "PASSED") Console.WriteLine($"{status} {c.Id} {c.Title}\n   {blocked ?? string.Join("\n   ", failures)}");
        return new(c.Id, c.Title, c.Trace, c.Level, c.Risk, status, Math.Round(watch.Elapsed.TotalMilliseconds), Regex.Replace(c.Expected, @"\s+", " "), obtained, $"evidencias/{c.Id}/", failures);
    }
}
