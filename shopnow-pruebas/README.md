# Pruebas automatizadas de ShopNow

Una API local creada a partir de `ShopNow - Contrato API.yaml` v1.6.0 y un ejecutor que prueba los 125 casos, las 16 hipótesis exploratorias y la carga PERF-01. **La API local no es el desarrollo real de ShopNow.**

Solo necesita el SDK de .NET 8. No descarga paquetes.

## Ejecutar

Desde esta carpeta:

| Qué | Comando |
|---|---|
| Todos los casos, las hipótesis y el reporte | `dotnet run --project tests/ShopNow.Tests` |
| Algunos casos, sin cambiar el reporte | `dotnet run --project tests/ShopNow.Tests -- --only TC-057,HYP-02` |
| PERF-01 (11 minutos) | `dotnet run --project tests/ShopNow.Tests -- --perf` |
| PERF-01 abreviada, en otra carpeta | `dotnet run --project tests/ShopNow.Tests -- --perf --ramp 5 --duration 30 --out C:\Temp\perf` |
| Crear el PowerPoint (requiere PowerPoint y Excel) | `powershell -ExecutionPolicy Bypass -File crear_presentacion.ps1` |
| Solo la API, para usarla con Postman | `dotnet run --project src/ShopNow.Api -- --urls http://localhost:5080 --TestControls true` |

Los resultados se guardan en `../resultados_qa/`. El ejecutor termina con código 0 si todo pasa.

## Estructura

| Archivo | Contenido |
|---|---|
| `src/ShopNow.Api/Domain.cs` | Cálculo de importes y modelo de datos |
| `src/ShopNow.Api/Store.cs` | Carrito, pedidos, stock, claves y vencimiento |
| `src/ShopNow.Api/Http.cs` | Validación de solicitudes y formato de respuestas |
| `src/ShopNow.Api/appsettings.json` | Reglas de IGV, envío, descuento y mínimo |
| `tests/ShopNow.Tests/Cases.cs` | Los 125 casos |
| `tests/ShopNow.Tests/Hypotheses.cs` | Las 16 hipótesis |
| `tests/ShopNow.Tests/Contract.cs` | Comparación de cada respuesta con el contrato |
| `tests/ShopNow.Tests/Load.cs` | PERF-01 |

Los títulos, las prioridades y los resultados esperados del reporte se leen de los CSV del proyecto. Si se agrega un caso al CSV sin su prueba, el ejecutor se detiene y lo indica.

## Si cambian el IGV o el envío

Cambia `Rules` en `appsettings.json`. Con `"ShippingIncludesIgv": true`, el envío lleva IGV. Después hay que actualizar los importes esperados en los documentos y en `Cases.cs`.

## Probar el sistema real

```
dotnet run --project tests/ShopNow.Tests -- --url https://ambiente-de-pruebas
```

- La dirección se indica sin `/v1`. Los tokens de los clientes A y B se toman de las variables `SHOPNOW_TOKEN_A` y `SHOPNOW_TOKEN_B`.
- **Usa solo un ambiente de pruebas:** los casos crean pedidos y cambian datos.
- Los casos preparan los datos con operaciones `/__test/...`, que no son parte del contrato. Desarrollo debe ofrecer algo equivalente; mientras no exista, los casos aparecen como `BLOCKED`.
