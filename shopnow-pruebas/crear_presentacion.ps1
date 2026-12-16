# Crea resultados_qa\presentacion_ejecutiva_qa.pptx con PowerPoint, a partir de los resultados guardados.
param([string]$Imagenes)
$ErrorActionPreference = 'Stop'
$qa = Join-Path (Split-Path $PSScriptRoot) 'resultados_qa'
$run = Get-Content -LiteralPath "$qa\resultados.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$load = Get-Content -LiteralPath "$qa\evidencias\PERF-01\resultado.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$salida = "$qa\presentacion_ejecutiva_qa.pptx"
$inv = [Globalization.CultureInfo]::InvariantCulture

$porId = @{}; foreach ($c in $run.cases) { $porId[$c.id] = $c }
function Get-Total($estado, $nivel) { @($run.cases | Where-Object { $_.status -eq $estado -and (-not $nivel -or $_.level -eq $nivel) }).Count }
$total = @($run.cases).Count; $ok = Get-Total 'PASSED'; $mal = Get-Total 'FAILED'; $bloq = Get-Total 'BLOCKED'
if ($mal + $bloq -gt 0) { throw "Hay $mal casos FAILED y $bloq BLOCKED. Los textos de la presentación suponen que todos pasan: revísalos antes de generarla." }
if (-not $load.passed) { throw 'PERF-01 no cumple. Revisa los textos de la presentación antes de generarla.' }
$fecha = $run.date.Substring(0, 10)

# Colores del tema: 13 texto, 14 fondo, 15 texto 2, 16 fondo 2, 5 a 10 acentos
$TX = 13; $BG = 14; $TX2 = 15; $BG2 = 16; $TEAL = 5; $ORANGE = 6; $GREEN = 7; $RED = 8; $GRAY = 9
function Get-Rgb($hex) { [Convert]::ToInt32($hex.Substring(0, 2), 16) + 256 * [Convert]::ToInt32($hex.Substring(2, 2), 16) + 65536 * [Convert]::ToInt32($hex.Substring(4, 2), 16) }

$app = New-Object -ComObject PowerPoint.Application
$abiertas = $app.Presentations.Count
$pres = $app.Presentations.Add(-1) # Los gráficos necesitan la ventana visible
try {
    $pres.PageSetup.SlideWidth = 960; $pres.PageSetup.SlideHeight = 540
    $master = $pres.SlideMaster
    $i = 1
    foreach ($h in '1B2B2A', 'FFFFFF', '0F4C4A', 'EEF4F3', '12716C', 'C8560B', '2E7D4F', 'B3261E', '5E6E6C', '7FB5B0', '12716C', '5E6E6C') { $master.Theme.ThemeColorScheme.Colors($i).RGB = Get-Rgb $h; $i++ }
    $master.Theme.ThemeFontScheme.MajorFont(1).Name = 'Cambria'
    $master.Theme.ThemeFontScheme.MinorFont(1).Name = 'Calibri'
    $plantilla = $null
    foreach ($l in $master.CustomLayouts) { if ($l.Shapes.Placeholders.Count -ge 1 -and $l.Index -eq 6) { $plantilla = $l } }
    $portada = $master.CustomLayouts(1)

    foreach ($s in $plantilla.Shapes) {
        if ($s.PlaceholderFormat.Type -eq 1) {
            $s.Left = 44; $s.Top = 26; $s.Width = 872; $s.Height = 78
            $s.TextFrame2.TextRange.Font.Size = 30; $s.TextFrame2.TextRange.Font.Bold = -1
            $s.TextFrame2.TextRange.Font.Fill.ForeColor.ObjectThemeColor = $TX2
            $s.TextFrame2.VerticalAnchor = 3; $s.TextFrame2.MarginLeft = 0; $s.TextFrame2.AutoSize = 0
        }
    }
    $portada.FollowMasterBackground = 0
    $portada.Background.Fill.ForeColor.ObjectThemeColor = $TX2
    foreach ($s in $portada.Shapes) {
        if ($s.PlaceholderFormat.Type -in 3, 4) {
            $s.Left = 60; $s.Width = 800; $s.TextFrame2.TextRange.ParagraphFormat.Alignment = 1; $s.TextFrame2.AutoSize = 0
            $s.TextFrame2.TextRange.Font.Fill.ForeColor.ObjectThemeColor = $BG
            if ($s.PlaceholderFormat.Type -eq 3) { $s.Top = 110; $s.Height = 130; $s.TextFrame2.VerticalAnchor = 4; $s.TextFrame2.TextRange.Font.Size = 44; $s.TextFrame2.TextRange.Font.Bold = -1 }
            else { $s.Top = 255; $s.Height = 90; $s.TextFrame2.TextRange.Font.Size = 20 }
        }
    }

    function Add-Slide($titulo, $notas) {
        $s = $pres.Slides.AddSlide($pres.Slides.Count + 1, $plantilla)
        $s.Shapes.Title.TextFrame2.TextRange.Text = $titulo
        $s.HeadersFooters.SlideNumber.Visible = -1
        $s.NotesPage.Shapes.Placeholders(2).TextFrame.TextRange.Text = $notas
        $s
    }
    function Add-Text($s, $x, $y, $w, $h, $texto, $size = 16, $color = $TX, [switch]$Bold, $align = 1, $anchor = 1) {
        $b = $s.Shapes.AddTextbox(1, $x, $y, $w, $h)
        $f = $b.TextFrame2
        $f.AutoSize = 0; $f.WordWrap = -1; $b.Height = $h
        $f.MarginLeft = 0; $f.MarginRight = 0; $f.MarginTop = 0; $f.MarginBottom = 0; $f.VerticalAnchor = $anchor
        $f.TextRange.Text = $texto; $f.TextRange.Font.Size = $size; $f.TextRange.Font.Fill.ForeColor.ObjectThemeColor = $color
        $f.TextRange.ParagraphFormat.Alignment = $align
        if ($Bold) { $f.TextRange.Font.Bold = -1 }
        $b
    }
    function Add-Box($s, $x, $y, $w, $h, $color, $forma = 5) {
        $b = $s.Shapes.AddShape($forma, $x, $y, $w, $h)
        $b.Fill.ForeColor.ObjectThemeColor = $color; $b.Line.Visible = 0
        if ($forma -eq 5) { $b.Adjustments.Item(1) = 8 / [Math]::Min($w, $h) }
        $b.AlternativeText = ''
        $b
    }
    function Add-Table($s, $y, $anchos, $filas, $size = 13, $alto = 40) {
        $sh = $s.Shapes.AddTable($filas.Count, $anchos.Count, 44, $y, 872, $alto * $filas.Count)
        $t = $sh.Table
        for ($c = 1; $c -le $anchos.Count; $c++) { $t.Columns($c).Width = $anchos[$c - 1] }
        for ($r = 1; $r -le $filas.Count; $r++) {
            for ($c = 1; $c -le $anchos.Count; $c++) {
                $cell = $t.Cell($r, $c); $v = ([string]$filas[$r - 1][$c - 1]) -replace '\b(TC|DUDA)-(?=\d)', ("`$1" + [char]0x2011)
                $tr = $cell.Shape.TextFrame2.TextRange
                $tr.Text = $v; $tr.Font.Size = $size; $tr.Font.Bold = 0
                $cell.Shape.TextFrame2.VerticalAnchor = 3
                $cell.Shape.TextFrame2.MarginTop = 3; $cell.Shape.TextFrame2.MarginBottom = 3
                if ($r -eq 1) { $cell.Shape.Fill.ForeColor.ObjectThemeColor = $TX2; $tr.Font.Fill.ForeColor.ObjectThemeColor = $BG; $tr.Font.Bold = -1 }
                else {
                    $cell.Shape.Fill.ForeColor.ObjectThemeColor = $(if ($r % 2) { $BG2 } else { $BG })
                    $tr.Font.Fill.ForeColor.ObjectThemeColor = $TX
                    if ($v -eq 'PASSED' -or $v.StartsWith([string][char]0x25CF)) { $tr.Font.Fill.ForeColor.ObjectThemeColor = $GREEN; $tr.Font.Bold = -1 }
                }
            }
            $t.Rows($r).Height = $alto
        }
        $sh
    }
    function Add-Bars($s, $x, $y, $w, $h, $titulo, $datos, $formato, $alt) {
        $esperado = ($datos | ForEach-Object { [double]$_[1] }) -join ';'
        $listo = $false
        # Mientras Excel arranca, el gráfico puede quedarse con los datos de ejemplo: se comprueba y se crea de nuevo
        for ($intento = 1; $intento -le 5 -and -not $listo; $intento++) {
            $sh = $s.Shapes.AddChart2(-1, 57, $x, $y, $w, $h, $true)
            $ch = $sh.Chart
            $ch.ChartData.Activate(); $wb = $null
            for ($k = 0; $k -lt 40 -and -not $wb; $k++) { Start-Sleep -Milliseconds 500; $wb = $ch.ChartData.Workbook }
            if ($wb) {
                $ws = $wb.Worksheets(1)
                $ws.Cells.ClearContents() | Out-Null
                $ws.Cells(1, 2).Value2 = $titulo
                $n = 2; foreach ($d in $datos) { $ws.Cells($n, 1).Value2 = [string]$d[0]; $ws.Cells($n, 2).Value2 = [double]$d[1]; $n++ }
                $ch.SetSourceData("='$($ws.Name)'!`$A`$1:`$B`$$($n - 1)", 2)
                Start-Sleep -Seconds 1
                $listo = $ch.SeriesCollection().Count -eq 1 -and (($ch.SeriesCollection(1).Values | ForEach-Object { [double]$_ }) -join ';') -eq $esperado
                $wb.Close()
            }
            if (-not $listo) { $sh.Delete(); Start-Sleep -Seconds 2 }
        }
        if (-not $listo) { throw "El gráfico '$titulo' no recibió sus datos" }
        $ch.HasLegend = $false; $ch.HasTitle = $true; $ch.ChartTitle.Text = $titulo
        $ch.ChartTitle.Format.TextFrame2.TextRange.Font.Size = 14
        $ch.ChartGroups(1).GapWidth = 55
        $ser = $ch.SeriesCollection(1)
        $ser.Format.Fill.ForeColor.ObjectThemeColor = $TEAL
        $ser.HasDataLabels = $true; $ser.DataLabels().NumberFormat = $formato; $ser.DataLabels().Font.Size = 14; $ser.DataLabels().Position = 2
        $ch.Axes(1).ReversePlotOrder = $true; $ch.Axes(1).TickLabels.Font.Size = 13
        foreach ($fuente in $ch.Axes(1).TickLabels.Font, $ser.DataLabels().Font, $ch.ChartTitle.Font) { $fuente.Color = Get-Rgb '1B2B2A' }
        $ch.Axes(2).MinimumScale = 0; $ch.Axes(2).MaximumScale = 1.2 * ($datos | ForEach-Object { [double]$_[1] } | Measure-Object -Maximum).Maximum; $ch.Axes(2).HasMajorGridlines = $false; $ch.HasAxis(2) = $false
        $sh.AlternativeText = $alt
        $ch
    }
    function Get-Estado($ids) { if (@($ids | Where-Object { $porId[$_].status -ne 'PASSED' }).Count -eq 0) { 'PASSED' } else { 'FAILED' } }
    function Get-Semaforo($ids) { if ((Get-Estado $ids) -eq 'PASSED') { [char]0x25CF + ' Correcto' } else { 'Con fallos' } }

    # 1. Portada
    $s = $pres.Slides.AddSlide(1, $portada)
    $s.Shapes.Placeholders(1).TextFrame2.TextRange.Text = 'ShopNow: resultados de la ejecución de pruebas'
    $s.Shapes.Placeholders(2).TextFrame2.TextRange.Text = "Gestión de Pedidos y Compras`rEjecución sobre una API local, $fecha"
    $b = Add-Box $s 60 375 560 62 $ORANGE
    $b.TextFrame2.TextRange.Text = 'Recomendación: NO-GO hasta probar el desarrollo real'
    $b.TextFrame2.TextRange.Font.Size = 20; $b.TextFrame2.TextRange.Font.Bold = -1; $b.TextFrame2.TextRange.Font.Fill.ForeColor.ObjectThemeColor = $BG
    $s.NotesPage.Shapes.Placeholders(2).TextFrame.TextRange.Text = 'La API local se creó a partir del contrato para preparar y comprobar las pruebas. No es el desarrollo de ShopNow.'

    # 2. Resumen
    $s = Add-Slide "Los $total casos pasan en la API local, pero falta probar el sistema real" "Fuente: reporte_ejecucion_casos.md. Además pasaron $(@($run.hypotheses).Count) hipótesis exploratorias automatizadas y la prueba de carga PERF-01."
    $x = 44
    foreach ($k in @(@($ok, 'Passed', $GREEN), @($mal, 'Failed', $RED), @($bloq, 'Blocked', $GRAY))) {
        $null = Add-Box $s $x 124 130 112 $BG2
        $null = Add-Text $s $x 134 130 62 ([string]$k[0]) 48 $k[2] -Bold -align 2 -anchor 3
        $null = Add-Text $s $x 200 130 24 $k[1] 16 $TX -align 2
        $x += 146
    }
    $datos = foreach ($p in 'P1', 'P2', 'P3', 'P4') { , @("$p $(@{P1='Crítica';P2='Alta';P3='Media';P4='Baja'}[$p])", (Get-Total 'PASSED' $p)) }
    $null = Add-Bars $s 44 254 422 250 'Casos aprobados por prioridad' $datos '0' 'Gráfico de barras: casos aprobados por prioridad, de P1 a P4'
    $null = Add-Box $s 506 124 410 380 $TX2
    $null = Add-Text $s 530 144 362 30 'Qué falta para un GO' 22 $BG -Bold
    $t = Add-Text $s 530 186 362 300 "Ejecutar los casos sobre el desarrollo real, con su base de datos y su módulo de pagos`rQue Contabilidad y Legal confirmen el IGV, los precios y el envío`rRepetir la prueba de carga en el ambiente de pruebas" 20 $BG
    $t.TextFrame2.TextRange.ParagraphFormat.SpaceAfter = 18
    $t.TextFrame2.TextRange.ParagraphFormat.Bullet.Visible = -1; $t.TextFrame2.TextRange.ParagraphFormat.Bullet.Type = 2
    $t.TextFrame2.TextRange.ParagraphFormat.FirstLineIndent = -22; $t.TextFrame2.TextRange.ParagraphFormat.LeftIndent = 22

    # 3. Parte 1: negocio
    $s = Add-Slide 'Parte 1. Las reglas que protegen el dinero y el stock están definidas y se pueden probar' 'El estado corresponde a la API local. Los mismos casos se explican a nivel técnico en la Parte 2.'
    $f = @(
        @('Qué se validó', 'Por qué importa al negocio', 'Casos', 'Estado en la API local'),
        @('Un reintento no crea otro pedido', 'Evita pedidos duplicados y stock reservado de más', 'TC-060, TC-061, TC-115', (Get-Semaforo 'TC-060', 'TC-061', 'TC-115')),
        @('La última unidad se vende una sola vez', 'Evita vender productos que no existen', 'TC-057', (Get-Semaforo 'TC-057')),
        @('El cliente paga el importe que aceptó', 'Evita reclamos por cambios de precio o descuento', 'TC-051, TC-092, TC-093', (Get-Semaforo 'TC-051', 'TC-092', 'TC-093')),
        @('Descuento, envío e IGV se calculan al céntimo', 'Un error se repetiría en cada pedido', 'TC-033 a TC-046, TC-105, TC-106', (Get-Semaforo ((33..46 | ForEach-Object { 'TC-{0:000}' -f $_ }) + 'TC-105', 'TC-106'))),
        @('Un pedido sin pagar libera su stock a los 30 minutos', 'Evita productos bloqueados sin venta', 'TC-068 a TC-072, TC-120 a TC-125', (Get-Semaforo 'TC-068', 'TC-069', 'TC-070', 'TC-071', 'TC-072', 'TC-120', 'TC-121', 'TC-122', 'TC-124', 'TC-125')),
        @('Nadie ve ni cambia los datos de otro cliente', 'Protege los datos personales', 'TC-029, TC-030, TC-065, TC-073, TC-091', (Get-Semaforo 'TC-029', 'TC-030', 'TC-065', 'TC-073', 'TC-091'))
    )
    $f[5][2] = 'TC-068 a TC-072, TC-120 a TC-122, TC-124, TC-125'
    $null = Add-Table $s 122 @(270, 270, 192, 140) $f 14 54

    # 4. Parte 1: decisión de IGV
    $s = Add-Slide 'El total de cada pedido puede cambiar: falta confirmar si el envío lleva IGV' 'Ejemplo de Solicitudes - ShopNow.md: producto de S/ 100.00 sin IGV y sin descuento, con envío de S/ 12.00.'
    $null = Add-Bars $s 44 122 500 300 'Total de un producto de S/ 100.00 con envío (S/)' @(@('Regla actual', 130.00), @('Si el envío lleva IGV', 132.16)) '0.00' 'Gráfico de barras: 130.00 con la regla actual y 132.16 si el envío lleva IGV'
    $null = Add-Text $s 44 434 500 60 'La API local permite activar el IGV del envío sin cambiar el código. Los resultados esperados de los casos sí tendrían que recalcularse.' 16 $GRAY
    $null = Add-Box $s 576 122 340 382 $BG2
    $null = Add-Text $s 600 142 292 28 'Contabilidad y Legal deben responder' 18 $TX2 -Bold
    $t = Add-Text $s 600 196 292 296 "¿El catálogo puede mostrar precios sin IGV?`r¿El envío lleva IGV?`r¿Los límites de S/ 20.00 y S/ 200.00 pueden evaluarse sin IGV?`r¿Es correcta la forma de redondear?" 18
    $t.TextFrame2.TextRange.ParagraphFormat.SpaceAfter = 12

    # 5. Parte 2: cómo se probó
    $s = Add-Slide 'Parte 2. Las pruebas tratan la API como una caja negra' 'Los errores se introdujeron uno por uno en una copia de la API. Afectan importes, stock, vencimiento, claves, acceso y concurrencia.'
    $pasos = @(@('Casos y prioridades', "$total casos leídos de los CSV del proyecto"), @('Ejecutor .NET 8', 'Prepara datos, reloj, pagos y fallos'), @('API local', '10 operaciones del contrato v1.6.0, por HTTP'), @('Evidencias', 'Solicitudes, registros y resumen por caso'))
    $x = 44; $n = 0
    foreach ($p in $pasos) {
        $null = Add-Box $s $x 126 194 128 $(if ($n -eq 2) { $TEAL } else { $BG2 })
        $col = $(if ($n -eq 2) { $BG } else { $TX })
        $null = Add-Text $s ($x + 14) 140 166 26 $p[0] 18 $col -Bold
        $null = Add-Text $s ($x + 14) 174 166 70 $p[1] 15 $col
        if ($n -lt 3) { $a = Add-Box $s ($x + 200) 181 20 18 $GRAY 33 }
        $x += 226; $n++
    }
    $x = 44
    foreach ($p in @(@('24 de 24', 'errores introducidos a propósito fueron detectados'), @('20 rondas', 'en cada caso de concurrencia: TC-057, TC-061 y TC-115'), @('100%', 'de las respuestas comparadas con el contrato: códigos, campos y formatos'))) {
        $null = Add-Text $s $x 296 270 58 $p[0] 44 $TEAL -Bold
        $null = Add-Text $s $x 358 262 70 $p[1] 16
        $x += 301
    }
    $null = Add-Text $s 44 456 872 44 'Límite: los datos están en memoria y la API procesa los pedidos uno a uno. La concurrencia real depende de la base de datos que use Desarrollo.' 16 $GRAY

    # 6. Parte 2: pedidos
    $s = Add-Slide 'Los reintentos y las solicitudes simultáneas dejan un solo pedido' 'Todos usan POST /v1/orders con las cabeceras Authorization e Idempotency-Key.'
    $f = @(
        @('Caso', 'Entrada a POST /orders', 'Respuesta', 'Estado final', 'Evidencia', 'Estado'),
        @('TC-060', 'Misma clave K-001 y mismos datos, dos veces', '201 y después 200, mismo id', '1 pedido; P01 de 10 a 9', 'evidencias/TC-060/', (Get-Estado 'TC-060')),
        @('TC-061', '2 simultáneas con la clave K-002', '201 y 200, mismo id', '1 pedido; P01 en 9', 'evidencias/TC-061/', (Get-Estado 'TC-061')),
        @('TC-115', '2 simultáneas con las claves K-009 y K-010', '201 y 409 PENDING_ORDER_EXISTS', '1 pedido; P01 en 9', 'evidencias/TC-115/', (Get-Estado 'TC-115')),
        @('TC-057', 'Clientes A y B compran a la vez P21, con stock 1', '201 y 409 INSUFFICIENT_STOCK', 'P21 en 0, nunca negativo', 'evidencias/TC-057/', (Get-Estado 'TC-057')),
        @('TC-063', 'La base de datos falla tras reservar el stock', '500 INTERNAL_ERROR', 'Sin pedido; P01 en 10', 'evidencias/TC-063/', (Get-Estado 'TC-063')),
        @('TC-065', 'GET /orders/{id} de otro cliente', '404 ORDER_NOT_FOUND', 'No se muestran datos', 'evidencias/TC-065/', (Get-Estado 'TC-065'))
    )
    $s.Shapes.Title.TextFrame2.TextRange.Text = 'Los reintentos, los fallos y las solicitudes simultáneas no dañan los pedidos'
    $f[0][1] = 'Entrada (POST /orders, salvo TC-065)'
    $null = Add-Table $s 122 @(66, 248, 200, 156, 126, 76) $f 13 54

    # 7. Parte 2: límites
    $s = Add-Slide 'Los importes y los plazos se comprobaron en su límite exacto' 'BVA: análisis de valores límite. El reloj de la API está detenido y la prueba lo adelanta.'
    $f = @(
        @('Caso', 'Operación', 'Valor límite', 'Resultado', 'Evidencia', 'Estado'),
        @('TC-040', 'GET /cart/summary', 'Neto de 200.00', 'Envío 0.00; total 236.00', 'evidencias/TC-040/', (Get-Estado 'TC-040')),
        @('TC-105', 'GET /cart/summary', 'Neto de 199.996 antes de redondear el descuento', 'Envío 0.00; total 236.00', 'evidencias/TC-105/', (Get-Estado 'TC-105')),
        @('TC-043', 'GET /cart/summary', 'IGV de 3.645', 'Se redondea a 3.65', 'evidencias/TC-043/', (Get-Estado 'TC-043')),
        @('TC-106', 'GET /cart/summary', 'Tope del descuento en 10.005', 'Descuento 10.01; total 39.54', 'evidencias/TC-106/', (Get-Estado 'TC-106')),
        @('TC-068 y TC-069', 'GET /orders/{id}', '29:59 y 30:00 desde la creación', 'PENDIENTE y CANCELADO; stock 8 y 10', 'evidencias/TC-069/', (Get-Estado 'TC-068', 'TC-069')),
        @('TC-124 y TC-125', 'GET /orders/{id}', '29:59 y 30:00 desde el inicio del pago', 'PENDIENTE y CANCELADO; stock 8 y 10', 'evidencias/TC-125/', (Get-Estado 'TC-124', 'TC-125'))
    )
    $null = Add-Table $s 122 @(88, 138, 234, 210, 126, 76) $f 13 54

    # 8. Parte 2: rendimiento
    $peor = ($load.rows | Measure-Object p95 -Maximum).Maximum
    $s = Add-Slide 'La prueba de carga funciona, pero sus tiempos no representan al sistema real' 'La pausa de 0,5 a 1,5 segundos entre acciones es un supuesto: el documento no la define.'
    $datos = foreach ($r in $load.rows) { , @($r.operation, $r.p95) }
    $null = Add-Bars $s 44 122 540 382 'p95 por operación (ms). Límite: 2000 ms' $datos '0.0' "Gráfico de barras: p95 por operación; el mayor es $($peor.ToString($inv)) ms"
    $null = Add-Box $s 616 122 300 382 $BG2
    $y = 142
    foreach ($p in @(@(([string]$load.users), "usuarios durante $($load.durationSeconds / 60) minutos"), @($load.requests.ToString('N0', $inv).Replace(',', ' '), 'solicitudes medidas'), @("$($load.errorRate.ToString($inv))%", 'de errores; el límite es 1%'))) {
        $null = Add-Text $s 640 $y 252 44 $p[0] 36 $TEAL -Bold
        $null = Add-Text $s 640 ($y + 46) 252 22 $p[1] 16
        $y += 86
    }
    $null = Add-Text $s 640 408 252 84 'Sin red ni base de datos, y en el mismo equipo. Hay que repetirla en el ambiente de pruebas.' 16 $ORANGE -Bold

    # 9. Parte 2: vacíos
    $s = Add-Slide 'Construir la API reveló cinco vacíos en el contrato' 'Detalle en la sección 4 de reporte_ejecucion_casos.md.'
    $f = @(
        @('ID', 'Qué no define el contrato', 'Qué hace la API local', 'Quién decide'),
        @('DUDA-01', 'Respuesta de POST /cart/items si la clave se repite con otros datos', '409 IDEMPOTENCY_KEY_REUSED', 'Tech Lead'),
        @('DUDA-02', 'Qué se informa primero: mínimo de S/ 20.00 o cambio de precio', 'Primero, el mínimo', 'Product Owner'),
        @('DUDA-03', 'Cómo explicar que otro dispositivo agregó un producto al carrito', '400 INVALID_PARAMETER, sin detalle', 'Product Owner'),
        @('DUDA-04', 'Cómo avisa el módulo de pagos que un pago se inició o terminó', 'Controles de prueba fuera del contrato', 'Tech Lead y equipo de pagos'),
        @('DUDA-05', 'Si P1 y P01 son el mismo producto', 'Los trata como distintos', 'Tech Lead')
    )
    $null = Add-Table $s 122 @(84, 372, 256, 160) $f 15 60

    # 10. Cierre
    $s = Add-Slide 'Tres pasos para llegar a una decisión de GO' 'Los textos de las solicitudes están en Solicitudes - ShopNow.md y figuran como no enviados.'
    $x = 44; $n = 1
    foreach ($p in @(
            @('Cerrar las reglas', "Enviar la consulta a Contabilidad y Legal.`rResolver los cinco vacíos del contrato.", 'Product Owner y Tech Lead'),
            @('Preparar el ambiente', "Habilitar el ambiente de pruebas, con control del reloj, pagos y fallos.`rCargar los 22 productos y los dos clientes de prueba.", 'Desarrollo'),
            @('Repetir la ejecución', "Ejecutar los $total casos y PERF-01 sobre el desarrollo real.`rHacer las tres sesiones exploratorias.", 'QA'))) {
        $null = Add-Box $s $x 126 276 330 $BG2
        $c = Add-Box $s ($x + 20) 146 44 44 $TEAL 9
        $c.TextFrame2.TextRange.Text = [string]$n; $c.TextFrame2.TextRange.Font.Size = 20; $c.TextFrame2.TextRange.Font.Bold = -1
        $c.TextFrame2.TextRange.Font.Fill.ForeColor.ObjectThemeColor = $BG
        $c.TextFrame2.MarginLeft = 0; $c.TextFrame2.MarginRight = 0
        $null = Add-Text $s ($x + 20) 206 236 28 $p[0] 20 $TX2 -Bold
        $t = Add-Text $s ($x + 20) 244 236 140 $p[1] 16
        $t.TextFrame2.TextRange.ParagraphFormat.SpaceAfter = 8
        $null = Add-Text $s ($x + 20) 412 236 26 "Responsable: $($p[2])" 14 $GRAY
        $x += 298; $n++
    }

    $null = $pres.SectionProperties.AddBeforeSlide(1, 'Resumen')
    $null = $pres.SectionProperties.AddBeforeSlide(3, 'Parte 1: enfoque ejecutivo')
    $null = $pres.SectionProperties.AddBeforeSlide(5, 'Parte 2: explicación técnica')
    $null = $pres.SectionProperties.AddBeforeSlide(10, 'Próximos pasos')
    $pres.SaveAs($salida)
    if ($Imagenes) { $pres.Export($Imagenes, 'PNG', 1280, 720) }
    "Creada: $salida"
}
finally {
    try { $pres.Close() } catch { } # No ocultar el error original
    if ($abiertas -eq 0 -and $app.Presentations.Count -eq 0) { $app.Quit() }
    [void][Runtime.InteropServices.Marshal]::ReleaseComObject($app)
}
