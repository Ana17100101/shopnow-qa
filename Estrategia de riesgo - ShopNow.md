# Estrategia de pruebas basada en riesgo: ShopNow

## 1. Contexto y restricciones
- **Sistema:** módulo de Gestión de Pedidos y Compras de ShopNow.
- **Alcance:** los 125 casos funcionales de `Casos de prueba - ShopNow.md`.
- **Límite de horas:** no se ha indicado. Por eso se define el orden de ejecución, pero no se reparten horas.
- **Base de los puntajes:** los problemas y las reglas del caso de negocio. No hay código ni historial de defectos, así que la probabilidad es una estimación que Desarrollo debe revisar.

Aplicar la escala de forma literal daría probabilidad 5 a casi todo, porque el módulo es nuevo. Para poder diferenciar, se usó este criterio:

| Probabilidad | Cuándo se asignó |
|---|---|
| 5 | Problema ya reportado por el negocio, concurrencia, proceso automático o cálculo sensible |
| 4 | Código nuevo que depende de otros cálculos, rutas o procesos |
| 3 | Validación u operación simple en código nuevo, o ampliación del catálogo existente |
| 2 | Consulta de solo lectura con una respuesta fija |

## 2. Matriz de priorización
Puntaje = impacto × probabilidad. P1: 16 a 25; P2: 10 a 15; P3: 5 a 9; P4: 1 a 4.

| Orden | Riesgo | Casos | Impacto | Probabilidad | Puntaje | Nivel | Estrategia | Justificación |
|---|---|---|---|---|---|---|---|---|
| 1 | Pedidos duplicados | TC-060, TC-061, TC-083, TC-104, TC-107, TC-108, TC-109, TC-110, TC-115 | 5 | 5 | 25 | P1 | Exhaustiva y automatizada | **Impacto:** Un duplicado genera otro pedido y reserva stock de más. **Probabilidad:** El negocio ya reporta duplicados por reintentos; hay solicitudes simultáneas. |
| 2 | Stock y transacción al crear el pedido | TC-055, TC-056, TC-057, TC-059, TC-063 | 5 | 5 | 25 | P1 | Exhaustiva y automatizada | **Impacto:** Se vendería stock inexistente o quedaría un pedido a medias. **Probabilidad:** Varias operaciones deben completarse o deshacerse juntas, con concurrencia. |
| 3 | Registro completo del pedido | TC-058, TC-095 | 5 | 5 | 25 | P1 | Exhaustiva y automatizada | **Impacto:** Es el flujo que genera los ingresos. **Probabilidad:** El negocio ya reporta pedidos con información incompleta. |
| 4 | Cambios de precio o descuento | TC-051, TC-052, TC-054, TC-092, TC-093, TC-111 | 5 | 5 | 25 | P1 | Exhaustiva y automatizada | **Impacto:** El cliente podría pagar un importe distinto del que aceptó. **Probabilidad:** El negocio ya reporta precios desactualizados y diferencias en el importe. |
| 5 | Descuentos y desglose del importe | TC-033, TC-035, TC-036, TC-037, TC-038, TC-106 | 5 | 5 | 25 | P1 | Exhaustiva y automatizada | **Impacto:** Un error cambia el importe de cada pedido con descuento. **Probabilidad:** El negocio ya reporta descuentos mal aplicados; el tope se evalúa por pedido. |
| 6 | Costo de envío | TC-039, TC-040, TC-041, TC-042, TC-105 | 5 | 4 | 20 | P1 | Exhaustiva y automatizada | **Impacto:** Se cobrarían o perderían S/ 12.00 por pedido. **Probabilidad:** Cálculo nuevo que depende del subtotal y los descuentos. |
| 7 | Acceso a datos de otro cliente | TC-029, TC-030, TC-091, TC-065, TC-073 | 5 | 4 | 20 | P1 | Exhaustiva y automatizada | **Impacto:** Expondría o alteraría datos personales y compras ajenas. **Probabilidad:** El control debe aplicarse por separado en carrito, pedido e historial. |
| 8 | Un solo pedido pendiente por cliente | TC-112, TC-113, TC-114 | 5 | 4 | 20 | P1 | Exhaustiva y automatizada | **Impacto:** Sin el límite, un cliente podría reservar todo el stock sin pagar; con un error, no podría volver a comprar. **Probabilidad:** Regla nueva que depende del estado y del vencimiento del pedido anterior. |
| 9 | Redondeo | TC-043, TC-044, TC-045, TC-046 | 4 | 5 | 20 | P1 | Exhaustiva y automatizada | **Impacto:** Son céntimos, pero se exige que el 100% de los importes sea correcto. **Probabilidad:** Cálculo nuevo, sensible al orden de las operaciones y al tipo de dato. |
| 10 | Vencimiento a los 30 minutos | TC-068, TC-069, TC-070, TC-071, TC-120, TC-121, TC-122, TC-124, TC-125 | 4 | 5 | 20 | P1 | Exhaustiva y automatizada | **Impacto:** Podría bloquear stock, devolverlo dos veces o cancelar un pedido confirmado. **Probabilidad:** Proceso automático nuevo que depende del reloj y puede repetirse. |
| 11 | Acceso sin credencial | TC-031, TC-067, TC-082 | 5 | 3 | 15 | P2 | Flujos principales y alternativos | **Impacto:** Expondría datos personales y compras. **Probabilidad:** Control habitual, pero debe aplicarse en cada ruta nueva. |
| 12 | Solicitud sin clave de control | TC-062 | 5 | 3 | 15 | P2 | Flujos principales y alternativos | **Impacto:** Sin la clave no se pueden evitar los duplicados. **Probabilidad:** Es una validación simple en código nuevo. |
| 13 | Stock en el carrito | TC-015, TC-016, TC-017, TC-026, TC-032 | 3 | 5 | 15 | P2 | Flujos principales y alternativos | **Impacto:** El stock se vuelve a validar al crear el pedido. **Probabilidad:** El negocio ya reporta intentos de compra sin stock. |
| 14 | Condiciones para crear el pedido | TC-047, TC-048, TC-049, TC-050, TC-053, TC-094, TC-116 | 4 | 3 | 12 | P2 | Flujos principales y alternativos | **Impacto:** Aceptaría pedidos no permitidos o bloquearía compras válidas. **Probabilidad:** Validaciones simples en código nuevo. |
| 15 | Dirección y teléfono válidos | TC-096, TC-097, TC-098, TC-099, TC-100, TC-101, TC-117, TC-118, TC-119, TC-123 | 4 | 3 | 12 | P2 | Flujos principales y alternativos | **Impacto:** El pedido no podría entregarse. **Probabilidad:** Validaciones simples en código nuevo. |
| 16 | Precio y disponibilidad en el catálogo | TC-001, TC-008, TC-009, TC-010, TC-087 | 4 | 3 | 12 | P2 | Flujos principales y alternativos | **Impacto:** Daría información incorrecta a todos los clientes. **Probabilidad:** El catálogo ya existe y se amplía. |
| 17 | Operaciones básicas del carrito | TC-011, TC-012, TC-018, TC-022, TC-023, TC-027 | 4 | 3 | 12 | P2 | Flujos principales y alternativos | **Impacto:** Impediría preparar la compra. **Probabilidad:** Operaciones simples en código nuevo. |
| 18 | Límites de cantidad | TC-013, TC-014, TC-019, TC-021, TC-024, TC-025 | 3 | 3 | 9 | P3 | Flujo principal y sesión exploratoria | **Impacto:** Permitiría superar 5 unidades; el cliente puede corregir la cantidad. **Probabilidad:** Validaciones simples en código nuevo. |
| 19 | Páginas, filtro y detalle del catálogo | TC-002, TC-003, TC-004, TC-084, TC-086, TC-088 | 3 | 3 | 9 | P3 | Flujo principal y sesión exploratoria | **Impacto:** Dificulta encontrar productos, pero hay otras formas de llegar a ellos. **Probabilidad:** El catálogo ya existe y se amplía. |
| 20 | Historial y detalle de pedidos propios | TC-064, TC-074, TC-075, TC-076, TC-077, TC-078 | 3 | 3 | 9 | P3 | Flujo principal y sesión exploratoria | **Impacto:** Afecta el seguimiento, no la compra; RF-06 tiene prioridad Media. **Probabilidad:** Consultas de solo lectura en código nuevo. |
| 21 | Carrito después de una cancelación | TC-072 | 2 | 4 | 8 | P3 | Flujo principal y sesión exploratoria | **Impacto:** El cliente puede corregir su carrito. **Probabilidad:** Depende del proceso automático de vencimiento. |
| 22 | Longitud máxima de la dirección | TC-102, TC-103 | 2 | 3 | 6 | P3 | Flujo principal y sesión exploratoria | **Impacto:** Afecta a pocas direcciones muy largas. **Probabilidad:** Validación simple en código nuevo. |
| 23 | Casos poco frecuentes del carrito | TC-020, TC-028, TC-034 | 2 | 3 | 6 | P3 | Flujo principal y sesión exploratoria | **Impacto:** Afecta a pocos usuarios y no altera pedidos. **Probabilidad:** Validaciones simples en código nuevo. |
| 24 | Consultas vacías, inválidas o inexistentes | TC-005, TC-006, TC-007, TC-085, TC-089, TC-090, TC-066, TC-079, TC-080, TC-081 | 2 | 2 | 4 | P4 | Prueba rápida; se puede diferir | **Impacto:** No altera datos ni impide comprar. **Probabilidad:** Solo lectura, con respuestas fijas y repetidas entre rutas. |

La prueba de rendimiento PERF-01 no forma parte de los 125 casos. Se propone como P1, con impacto 4 y probabilidad 4 (16 puntos): una lentitud afectaría a todos los clientes y todavía no hay mediciones.

## 3. Distribución y riesgo residual

| Nivel | Prioridad en el CSV | Casos | Si falta tiempo |
|---|---|---|---|
| P1 | Crítica | 54 | Se ejecutan todos |
| P2 | Alta | 37 | Se ejecutan todos |
| P3 | Media | 24 | Se ejecuta el flujo principal y una sesión exploratoria de 15 a 30 minutos |
| P4 | Baja | 10 | Se difieren primero |

- **P1 y P2 suman 91 de 125 casos (73%).** Es el porcentaje de casos, no de horas.
- **Recomendación:** ejecutar los 125 casos en el orden de la matriz y recortar solo si el tiempo no alcanza.
- **Riesgo residual si se difiere P4:** podrían pasar respuestas incorrectas ante páginas fuera de rango, filtros sin resultados o identificadores inexistentes. No afectan importes, stock ni pedidos.
- **Riesgo residual si se recorta P3:** podrían pasar errores en los límites de cantidad, la paginación o el historial.

### Qué puede bloquear los casos P1
- **IGV y envío:** si Contabilidad o Legal cambian las reglas, hay que recalcular los importes esperados antes de ejecutar los casos que los usan.
- **Ambiente:** se necesitan dos clientes, control del reloj y una forma de simular fallos.
- **Pagos:** TC-120 a TC-122, TC-124 y TC-125 necesitan simular un pago. Si no es posible, se ejecutan con el módulo de pagos y no cuentan para el GO de este módulo.

## 4. Criterios de salida

**GO:** deben cumplirse todos.
- El 100% de los casos P1 está ejecutado y aprobado, salvo TC-120 a TC-122, TC-124 y TC-125 si no se pueden simular pagos.
- El 100% de los casos P2 está ejecutado y como máximo el 10% falla, sin defectos críticos o bloqueantes.
- PERF-01 cumple los límites definidos en la sección 4 de los casos de prueba.
- Contabilidad y Legal confirmaron las reglas de IGV, precios y envío.
- El Product Owner aceptó por escrito los casos P3 y P4 fallidos o no ejecutados.

**NO-GO:** si no se cumple cualquiera de los anteriores.

## 5. Mensaje para el Product Owner
> Priorizamos los 125 casos de prueba de ShopNow según su riesgo. Los 54 casos críticos cubren pedidos duplicados, stock, importes, vencimiento de pedidos y acceso a datos de otros clientes; deben aprobarse antes de salir a producción, salvo cinco casos de pago que podrían pasar al módulo de pagos. También ejecutaremos los 37 casos de prioridad alta. Si el tiempo no alcanza, diferiremos primero los 10 de prioridad baja y luego reduciremos los 24 de prioridad media. Estos no afectan el cobro ni la reserva de stock, pero incluyen el límite de 5 unidades por producto. Para cerrar los importes necesitamos que Contabilidad y Legal confirmen las reglas de IGV y envío. ¿Apruebas este alcance y el riesgo que queda?