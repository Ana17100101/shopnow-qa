# Auditoría de Historias de Usuario: ShopNow

**Documento auditado:** `Historia de usuario- ShopNow.txt` (HU-01 a HU-03, módulo Gestión de Pedidos y Compras).

**Contexto contrastado:** `Caso de negocio.docx` (problemas, KPIs, reglas de negocio y RF-01 a RF-06).

## Resultado

**Ninguna HU está lista para el Sprint, pero la base es buena:** hay requerimientos identificados y límites numéricos claros. Lo que falta se concentra en cómo se calcula el importe, cómo se protege el stock y cuál es el contrato de la API.

| HU | Estimable | Testable | Hallazgos | Principal pendiente |
|---|---|---|---|---|
| HU-01 Catálogo | 4 | 3 | 6 (1 alto) | **Actualizada con las respuestas.** Falta aprobar el contrato y definir la carga |
| HU-02 Carrito | 3 | 3 | 8 (4 altos) | **Cálculo del importe resuelto.** Falta aprobar el contrato y definir el comportamiento del carrito |
| HU-03 Pedidos | 3 | 3 | 9 (5 altos) | **Monto mínimo, precio, pago, estado inicial y reserva de stock resueltos.** Faltan la confirmación y los reintentos |
| HU-04 Historial | — | — | — | **Nueva.** Reglas de negocio resueltas; faltan la aprobación del contrato y los puntos técnicos |

## Reglas del caso de negocio que no están en las HU

| Regla o requerimiento | HU que debería cubrirla |
|---|---|
| Descuento máximo del 30% por pedido | HU-02, CA-05 |
| Descuentos solo para productos participantes | HU-02, CA-05 |
| Máximo de 5 unidades también al **agregar** (RF-02) | HU-02, CA-01: solo se valida al actualizar |
| Actualizar el stock al confirmar el pedido | HU-03 |
| Consultar los pedidos de un cliente (RF-06 y "historial" en el alcance) | HU-04, nueva |
| Evitar precios desactualizados en el carrito (problema 1.2) | HU-02 y HU-03 |
| Respuesta en un máximo de 2 segundos (KPI) | Las tres |

## Ambigüedades que cambian lo que paga el cliente

**1. Monto mínimo de S/ 20.00: RESUELTO, se compara con el subtotal.** Se evalúa antes del descuento, sin IGV y sin envío. Así, una compra de S/ 8.00 no cumple el mínimo aunque el envío la lleve a S/ 20.00. Con el descuento máximo del 30%, un pedido aceptado puede quedar en un neto de S/ 14.00.

**2. Envío gratis desde S/ 200.00: RESUELTO, se evalúa después del descuento.** Ejemplo con subtotal de S/ 250.00 y descuento de S/ 60.00:

| Base usada | Comparación | Envío | Total sin IGV |
|---|---|---|---|
| Antes del descuento | 250.00 >= 200.00 | 0.00 | S/ 190.00 |
| Después del descuento | 190.00 < 200.00 | 12.00 | S/ 202.00 |

**3. Descuento superior al 30%: RESUELTO, se limita al 30%.** Se aplica sobre el subtotal de todo el pedido, porque la regla del caso de negocio dice "por pedido".

**4. IGV: RESUELTO, 18% solo sobre los productos y en una línea aparte.** El envío no lleva IGV. Ejemplo con neto de S/ 100.00, envío de S/ 12.00 e IGV del 18%:

| Tratamiento | IGV | El cliente paga |
|---|---|---|
| El módulo no lo suma | 0.00 | S/ 112.00 |
| Se suma a productos y envío | 20.16 | S/ 132.16 |
| **Se suma solo a productos (elegido)** | 18.00 | S/ 130.00 |

Antes de desarrollar, conviene validar dos puntos: con contabilidad, que el envío no lleve IGV; con el área legal, si el catálogo puede mostrar precios sin IGV. El caso de negocio no menciona el IGV, así que RF-03 debería actualizarse.

## Decisiones pendientes

**`[PS-xx: X]` equivale a `[POR DEFINIR - propuesta: X]`.** Las propuestas no están confirmadas por el negocio, salvo las marcadas como RESUELTO. Las calificaciones y hallazgos corresponden a las HU originales.

**Los totales de los escenarios incluyen el IGV de los productos.** Los precios, subtotales y descuentos no lo incluyen.

| ID | Dato por definir | Propuesta | Afecta a |
|---|---|---|---|
| PS-01 | Contrato de la API: rutas, campos y códigos | **RESUELTO:** `ShopNow - Contrato API.yaml` v1.0.0, definitivo | Todas |
| PS-02 | Base del monto mínimo | **RESUELTO (PO):** subtotal antes del descuento, sin IGV ni envío, >= 20.00 | HU-03 |
| PS-03 | Base del envío gratuito | **RESUELTO (PO):** subtotal menos descuento, >= 200.00 | HU-02, HU-03 |
| PS-04 | Descuento mayor al 30% | **RESUELTO (PO):** se limita al 30% del subtotal del pedido | HU-02, HU-03 |
| PS-05 | Decimales del descuento y del IGV | **RESUELTO (PO):** se redondean a 2 decimales. Se aplica el criterio habitual, medio hacia arriba (3.645 pasa a 3.65), una vez sobre el descuento total y una vez sobre el IGV total | HU-02, HU-03 |
| PS-06 | Productos sin stock en el catálogo | **RESUELTO (PO):** se muestran como `AGOTADO` | HU-01 |
| PS-07 | Paginación del catálogo | **RESUELTO:** 5 productos por página | HU-01 |
| PS-08 | Cambio de precio con el producto en el carrito | **RESUELTO:** se compara el precio de cada producto; si alguno cambió, no se crea el pedido (409 `PRICE_CHANGED`) y se devuelven los precios vigentes y el importe actualizado. También aplica si cambia un descuento | HU-02, HU-03 |
| PS-09 | Identificador de solicitud | **RESUELTO:** cabecera `Idempotency-Key` obligatoria, con vigencia de 24 h. Con los mismos datos devuelve HTTP 200 y el mismo pedido; con datos distintos, HTTP 409 `IDEMPOTENCY_KEY_REUSED` | HU-03 |
| PS-10 | Estados del pedido | **RESUELTO (PO):** solo `PENDIENTE`, `CONFIRMADO` y `CANCELADO`. El envío y la entrega quedan fuera | HU-03, HU-04 |
| PS-11 | ¿El pago forma parte del módulo? | **RESUELTO (PO):** queda fuera de alcance | HU-03 |
| PS-12 | Momento en que se descuenta el stock | **RESUELTO (PO):** se reserva al crear el pedido `PENDIENTE`, en la misma transacción. Agregar al carrito no reserva. Se devuelve si el pedido se cancela | HU-02, HU-03 |
| PS-13 | Carrito después del pedido | **RESUELTO (PO):** se vacía al crear el pedido. No se restaura si el pedido se cancela | HU-03 |
| PS-14 | Acceso a carritos y pedidos ajenos | **RESUELTO:** el cliente se obtiene de la credencial y el acceso ajeno devuelve 404. Se valida con dos clientes autenticados | HU-02, HU-03, HU-04 |
| PS-15 | Historial de pedidos (RF-06) | **RESUELTO (PO):** va en una HU aparte, HU-04 | HU-04 |
| PS-16 | Carga para medir el KPI de 2 s | **RESUELTO:** p95 <= 2 s con 50 usuarios concurrentes durante 10 minutos, 1000 productos y un máximo de 1% de errores | Todas |
| PS-17 | IGV | **RESUELTO:** 18% solo sobre productos, después del descuento y en una línea propia. Los límites de 20.00 y 200.00 se evalúan sin IGV. Queda la validación de contabilidad y del área legal | HU-01, HU-02, HU-03 |
| PS-18 | Confirmación de un pedido `PENDIENTE` | **RESUELTO:** si no se confirma en 30 minutos, pasa a `CANCELADO` y devuelve el stock. La confirmación corresponde al siguiente módulo, el de pagos | HU-03 |
| PS-19 | Paginación del historial | **RESUELTO (PO):** 5 pedidos por página | HU-04 |
| PS-20 | Dirección de envío del pedido | **RESUELTO:** se guarda al crear el pedido, con dirección, distrito y teléfono obligatorios | HU-03 |

---

> **Actualización del 2026-12-15:** las decisiones de la tabla están resueltas, salvo los detalles que indica cada fila. Las secciones siguientes son el registro de la auditoría y conservan las marcas `[PS-xx]` y los pendientes de ese momento. Las versiones vigentes son `Lista de HU refinadas.txt`, `ShopNow - Contrato API.yaml` y `Casos de prueba - ShopNow.md`.

# HU-01: Consulta del catálogo de productos

## Paso 1: INVEST

| Criterio | Nota | Comentario |
|---|---|---|
| Independent | 5 | No depende de otra historia |
| Negotiable | 4 | No impone una solución |
| Valuable | 5 | Es el inicio de la compra |
| Estimable | 4 | Operaciones y campos claros; faltan la paginación y el contrato |
| Small | 4 | Tres consultas relacionadas |
| Testable | 3 | Los campos del listado son verificables; "disponibles", "toda la información" y "respuesta de error" no son exactos |

## Paso 2: Vacíos y ambigüedades

| ID Hallazgo | Severidad | Categoría de Defecto | Criterio Original Afectado | Riesgo en Producción / Impacto | Regla o RF Omitido |
|---|---|---|---|---|---|
| H1-01 | Alta | Ambigüedad / regla inexacta | CA-04 y general: "respuesta de error" | Sin rutas ni códigos no se puede automatizar ninguna de las tres HU | RF-01; PS-01 |
| H1-02 | Media | Ambigüedad / regla inexacta | CA-01 y CA-05: "disponibles" | No dice si un producto con stock 0 se oculta o se muestra agotado | RF-01; PS-06 |
| H1-03 | Media | Fronteras de datos | CA-01 | Sin límite de página, un catálogo grande incumple los 2 segundos | RF-01, KPI de tiempo; PS-07 |
| H1-04 | Media | Ambigüedad / regla inexacta | CA-02: "toda la información" | No indica qué campos tiene el detalle que no estén en el listado | RF-01; PS-01 |
| H1-05 | Media | Flujos omitidos | CA-03 | No distingue una categoría sin productos de una que no existe | RF-01; PS-01 |
| H1-06 | Media | Flujos omitidos | Sin criterio | No menciona el máximo de 2 segundos ni la respuesta si el servicio falla | KPI de tiempo; PS-16 |

La concurrencia no presenta defectos: es una consulta de solo lectura. El stock mostrado es informativo y se valida de nuevo en HU-02 y HU-03.

## Paso 3: Preguntas "Three Amigos" y respuestas

| Para | Pregunta | Respuesta | Efecto |
|---|---|---|---|
| Product Owner | ¿Los productos sin stock se ocultan o se muestran como agotados? | Se muestran como agotados | Cierra H1-02 y PS-06 |
| Product Owner | ¿Qué información adicional muestra el detalle? | El descuento vigente | Cierra H1-04 |
| Tech Lead | ¿Dónde está el contrato y qué códigos devuelve? | No existe; se pidió generarlo | Borrador en `ShopNow - Contrato API.yaml`: 404 si el producto no existe y 400 si el identificador está mal formado. Falta aprobarlo (PS-01) |
| Tech Lead | ¿Cuántos productos hay y qué paginación se usará? | 5 por página | Cierra H1-03 y PS-07. **La cantidad de productos sigue sin respuesta** (PS-16) |

H1-05 queda resuelto en el borrador: una categoría inexistente devuelve una lista vacía, igual que una sin productos. Falta aprobarlo.

## Paso 4: Historia mejorada

**Como** cliente de ShopNow,
**quiero** consultar el catálogo por páginas, filtrarlo por categoría y ver el detalle de un producto,
**para** conocer su precio, descuento y disponibilidad antes de comprar.

**Reglas y restricciones**
- El listado incluye identificador, nombre, descripción, precio, categoría y stock (RF-01).
- El detalle incluye los mismos campos y el descuento vigente. Si no hay descuento, el campo es `null`.
- Un producto con stock 0 se muestra como `AGOTADO`, tanto en el listado como en el detalle.
- El listado devuelve 5 productos por página. La primera página es la 1.
- Los precios están en soles, con 2 decimales.
- Tiempo de respuesta máximo: 2 segundos (KPI), medido como `[PS-16: p95]`.
- Es solo lectura: no requiere `idempotency_key`.
- Rutas, campos y códigos: `ShopNow - Contrato API.yaml` `[PS-01: borrador por aprobar]`.

**Criterios de aceptación para reemplazar en la HU**

| ID | Criterio |
|---|---|
| CA-01 | Cuando el cliente consulta el catálogo, el sistema retorna HTTP 200 con un máximo de 5 productos por página, incluidos los que no tienen stock, marcados como `AGOTADO`. Cada producto incluye identificador, nombre, descripción, precio, categoría y stock. |
| CA-02 | Cuando el cliente consulta un producto por su identificador, el sistema retorna HTTP 200 con los campos del listado y el descuento vigente, o `null` si no tiene descuento. |
| CA-03 | Cuando el cliente filtra por categoría, el sistema retorna únicamente los productos de esa categoría. Si no hay ninguno, retorna HTTP 200 y una lista vacía. |
| CA-04 | Cuando el producto no existe, el sistema retorna HTTP 404 con código `PRODUCT_NOT_FOUND`. Cuando el identificador tiene un formato inválido, retorna HTTP 400 con código `INVALID_PARAMETER`. |
| CA-05 | Cuando el catálogo no contiene productos, el sistema retorna HTTP 200 y una lista vacía. |
| CA-06 | Cuando se solicita una página menor que 1, el sistema retorna HTTP 400. Cuando se solicita una página posterior a la última, retorna HTTP 200 y una lista vacía. |

CA-05 cambia de sentido: antes decía "productos disponibles". Como los agotados ahora se muestran, un catálogo con todos sus productos sin stock ya no devuelve una lista vacía.

```gherkin
Feature: Consultar el catálogo de ShopNow

  Background:
    Given el catálogo contiene únicamente estos productos:
      | id | nombre   | precio  | categoría  | stock | descuento vigente |
      | P1 | Laptop   | 2500.00 | tecnologia | 10    | ninguno           |
      | P2 | Audífono | 80.00   | accesorios | 0     | ninguno           |
      | P3 | Mouse    | 40.00   | accesorios | 5     | 10%               |

  # RF-01
  Scenario: Consulta del listado con un producto agotado
    When envía GET /products
    Then la respuesta es HTTP 200 en 2 segundos o menos
    And "items" contiene exactamente P1, P2 y P3
    And cada producto incluye id, name, description, price, currency, category, stock y availability
    And P2 tiene stock 0 y availability "AGOTADO"
    And P1 y P3 tienen availability "DISPONIBLE"
    And page es 1, pageSize es 5, totalItems es 3 y totalPages es 1

  # RF-01
  Scenario Outline: Detalle de un producto
    When envía GET /products/<id>
    Then la respuesta es HTTP 200
    And price es "<precio>", stock es <stock> y availability es "<disponibilidad>"
    And currentDiscount es <descuento>

    Examples:
      | id | precio | stock | disponibilidad | descuento          |
      | P3 | 40.00  | 5     | DISPONIBLE     | {"percentage": 10} |
      | P2 | 80.00  | 0     | AGOTADO        | null               |

  # RF-01
  Scenario Outline: Límite entre disponible y agotado
    Given el stock de P1 es <stock>
    When envía GET /products/P1
    Then la respuesta es HTTP 200
    And availability es "<disponibilidad>"

    Examples:
      | stock | disponibilidad |
      | 0     | AGOTADO        |
      | 1     | DISPONIBLE     |

  # RF-01
  Scenario Outline: Filtro por categoría
    When envía GET /products con category=<categoria>
    Then la respuesta es HTTP 200
    And los identificadores devueltos son exactamente <ids>

    Examples:
      | categoria  | ids      |
      | accesorios | [P2, P3] |
      | tecnologia | [P1]     |
      | no-existe  | []       |

  # RF-01
  Scenario Outline: Límites de la paginación
    Given el catálogo contiene 11 productos
    When envía GET /products con page=<page>
    Then la respuesta es HTTP <http>
    And el resultado es "<resultado>"

    Examples:
      | caso         | page | http | resultado                |
      | mínimo - 1   | 0    | 400  | code = INVALID_PARAMETER |
      | mínimo       | 1    | 200  | 5 productos              |
      | intermedia   | 2    | 200  | 5 productos              |
      | última       | 3    | 200  | 1 producto               |
      | última + 1   | 4    | 200  | 0 productos              |
      | no numérico  | abc  | 400  | code = INVALID_PARAMETER |

  # RF-01
  Scenario: Las páginas no repiten ni omiten productos
    Given el catálogo contiene 11 productos
    When consulta las páginas 1, 2 y 3
    Then las tres respuestas son HTTP 200
    And en conjunto contienen 11 identificadores distintos

  # RF-01
  Scenario Outline: Producto inexistente o identificador mal formado
    When envía GET /products/<id>
    Then la respuesta es HTTP <http>
    And "code" es "<code>"

    Examples:
      | caso                  | id         | http | code              |
      | inexistente           | P99999999  | 404  | PRODUCT_NOT_FOUND |
      | sin prefijo           | 123        | 400  | INVALID_PARAMETER |
      | sin dígitos           | P          | 400  | INVALID_PARAMETER |
      | un dígito de más      | P123456789 | 400  | INVALID_PARAMETER |

  # RF-01
  Scenario: Catálogo sin productos
    Given el catálogo no contiene productos
    When envía GET /products
    Then la respuesta es HTTP 200
    And "items" es []
    And totalItems es 0 y totalPages es 0

  # RF-01
  @requiere-simular-fallo
  Scenario: Timeout y reintento
    Given el almacén de productos no responde
    When envía GET /products
    Then la respuesta es HTTP 504 con code "TIMEOUT"
    When el almacén se recupera y repite la solicitud
    Then la respuesta es HTTP 200
    And "items" contiene exactamente P1, P2 y P3
```

**Estado: lista para el Sprint cuando se cumplan dos condiciones.**
1. El Tech Lead aprueba el contrato, incluidos el formato del identificador (`P` y de 1 a 8 dígitos) y los códigos de error (PS-01).
2. Se define la cantidad de productos y la carga con la que se medirán los 2 segundos (PS-16). Si no se conoce aún, el rendimiento puede pasar a una tarea aparte.

---

# HU-02: Gestión del carrito de compras

## Paso 1: INVEST

| Criterio | Nota | Comentario |
|---|---|---|
| Independent | 4 | Solo necesita el catálogo |
| Negotiable | 4 | No impone una solución |
| Valuable | 5 | Muestra el importe antes de comprar |
| Estimable | 3 | Las operaciones son claras; el cálculo tiene reglas sin resolver |
| Small | 3 | Une gestión del carrito (RF-02) y cálculo de importes (RF-03, prioridad Crítica) |
| Testable | 3 | CA-02 y la tarifa de envío tienen límites exactos; "descuentos correspondientes" no permite calcular el total esperado |

## Paso 2: Vacíos y ambigüedades

| ID Hallazgo | Severidad | Categoría de Defecto | Criterio Original Afectado | Riesgo en Producción / Impacto | Regla o RF Omitido |
|---|---|---|---|---|---|
| H2-01 | Alta | Ambigüedad / regla inexacta | CA-05: "compras iguales o superiores a S/ 200.00" | No dice si se evalúa antes o después del descuento: diferencia de S/ 12.00 por pedido | RF-03; PS-03 |
| H2-02 | Alta | Ambigüedad / regla inexacta | CA-05: "descuentos correspondientes" | Omite el tope del 30% y la condición de producto participante: pérdida directa de margen | RF-03 y reglas de descuento; PS-04 |
| H2-03 | Alta | Fronteras de datos | CA-01 | Al agregar solo se valida que exista y tenga stock. Agregar 3 y luego 3 daría 6 unidades | RF-02, máximo de 5 unidades |
| H2-04 | Alta | Seguridad | Sin criterio | No indica que cada cliente solo acceda a su carrito | RF-02; PS-14 |
| H2-05 | Media | Ambigüedad / regla inexacta | CA-05 | Sin regla de redondeo ni de IGV, el carrito y el pedido pueden diferir en céntimos | RF-03, KPI de importes; PS-05 |
| H2-06 | Media | Flujos omitidos | CA-04: "precios unitarios" | No dice si muestra el precio vigente o el del momento en que se agregó, problema ya reportado por el negocio | Problema 1.2; PS-08 |
| H2-07 | Media | Flujos omitidos | CA-03 y CA-05 | Falta el resultado con carrito vacío (¿envío de S/ 12.00?) y al eliminar un producto que no está | RF-02, RF-03; PS-01 |
| H2-08 | Media | Concurrencia | CA-01 | Un doble toque en "Agregar" puede sumar 2 unidades, y dos sesiones pueden superar el máximo | RF-02; PS-01 |

## Paso 3: Preguntas "Three Amigos"

**Product Owner**
1. ¿El envío gratuito se evalúa antes o después del descuento, y los precios incluyen IGV?
2. Si los descuentos superan el 30%, ¿se limitan al 30%? ¿El porcentaje se calcula sobre todo el pedido o solo sobre los productos participantes?

**Respuestas del Product Owner**

| Tema | Respuesta | Efecto |
|---|---|---|
| Envío gratuito | Se evalúa después del descuento | Cierra H2-01 y PS-03 |
| Descuento mayor al 30% | Se limita al 30% | Cierra H2-02 y PS-04 |
| IGV | Los precios no lo incluyen; se suma el 18% solo a los productos y los límites se evalúan sin IGV | Cierra PS-17 |
| Redondeo | Se redondea a 2 decimales (corrige la respuesta inicial) | Cierra H2-05 y PS-05 |

**Tech Lead**
1. ¿Agregar un producto que ya está en el carrito suma cantidades, y cómo se evita que dos solicitudes simultáneas superen las 5 unidades?
2. ¿El carrito guarda el precio o lo consulta en cada lectura, y el mismo componente calcula el importe del carrito y el del pedido?

## Paso 4: Historia mejorada

**Recomendación:** separarla en HU-02A (gestión del carrito, RF-02) y HU-02B (cálculo del importe, RF-03). Así la primera puede avanzar mientras el negocio define las reglas de cálculo.

**Como** cliente de ShopNow,
**quiero** administrar los productos de mi carrito y ver el desglose de su importe,
**para** saber exactamente cuánto pagaré antes de generar el pedido.

**Reglas y restricciones**
- Cantidad por producto: entero, `1 <= cantidad <= 5` y `cantidad <= stock` (RF-02). Se valida al agregar y al actualizar, sobre la cantidad **resultante**.
- Una operación rechazada no modifica el carrito.
- El carrito muestra siempre el precio y el descuento vigentes, no los del momento en que se agregó el producto.
- Agregar un producto al carrito no reserva stock; se reserva al crear el pedido.
- El cliente solo accede a su propio carrito `[PS-14]`.
- Cálculo (RF-03):
  1. `subtotal` = suma de precio × cantidad.
  2. `descuento` = suma de los descuentos de productos participantes, con un máximo del 30% del `subtotal`, redondeado a 2 decimales.
  3. `neto` = `subtotal` - `descuento`.
  4. `envío` = 0.00 si `neto >= 200.00`; en otro caso, 12.00.
  5. `igv` = 18% del `neto`. El envío no lleva IGV. Se redondea a 2 decimales.
  6. `total` = `neto` + `igv` + `envío`.
- El límite de envío gratuito se compara con el `neto`, sin IGV.
- Importes en soles con 2 decimales. El descuento total y el IGV total se redondean una sola vez, medio hacia arriba; así el desglose siempre suma el total. No se redondea por producto.
- Un carrito vacío devuelve todos los importes en `[PS-01: 0.00]`, incluido el envío.
- Para evitar el doble toque al agregar, la solicitud lleva `[PS-09: Idempotency-Key]`.
- Tiempo de respuesta máximo: 2 segundos (KPI).

```gherkin
Feature: Gestionar el carrito de compras (HU-02A)

  Background:
    Given un cliente autenticado con el carrito vacío
    And el producto P1 cuesta 50.00 y tiene stock 10
    And el producto P2 cuesta 30.00 y tiene stock 3
    And el producto P3 tiene stock 0

  # RF-02
  Scenario: Agregar, consultar y eliminar
    When agrega 2 unidades de P1 y 1 unidad de P2
    And consulta su carrito
    Then la respuesta es HTTP 200
    And P1 tiene cantidad 2, precio unitario 50.00 y subtotal 100.00
    And P2 tiene cantidad 1, precio unitario 30.00 y subtotal 30.00
    When elimina P1 y consulta su carrito
    Then la respuesta es HTTP 200
    And el carrito contiene únicamente P2 con subtotal 30.00

  # RF-02
  Scenario Outline: Límites al actualizar la cantidad
    Given el carrito contiene 2 unidades de <producto>
    When actualiza la cantidad de <producto> a <cantidad>
    Then la respuesta es HTTP <http>
    And "code" es "<code>"
    And la cantidad final de <producto> es <final>

    Examples: códigos propuestos en [PS-01]
      | caso              | producto | cantidad | http | code                  | final |
      | mínimo - 1        | P1       | 0        | 422  | INVALID_QUANTITY      | 2     |
      | mínimo            | P1       | 1        | 200  | (sin código)          | 1     |
      | máximo            | P1       | 5        | 200  | (sin código)          | 5     |
      | máximo + 1        | P1       | 6        | 422  | MAX_QUANTITY_EXCEEDED | 2     |
      | igual al stock    | P2       | 3        | 200  | (sin código)          | 3     |
      | stock + 1         | P2       | 4        | 422  | INSUFFICIENT_STOCK    | 2     |
      | decimal           | P1       | 1.5      | 400  | INVALID_PARAMETER     | 2     |

  # RF-02. Cierra el vacío de CA-01.
  Scenario Outline: Límite acumulado al agregar
    Given el carrito contiene 3 unidades de P1
    When agrega <nuevas> unidades de P1
    Then la respuesta es HTTP <http>
    And la cantidad final de P1 es <final>

    Examples: códigos propuestos en [PS-01]
      | nuevas | http | final |
      | 2      | 200  | 5     |
      | 3      | 422  | 3     |

  # RF-02
  Scenario Outline: Producto que no se puede agregar
    When agrega 1 unidad de <producto>
    Then la respuesta es HTTP <http>
    And "code" es "<code>"
    And el carrito sigue vacío

    Examples: códigos propuestos en [PS-01]
      | producto  | http | code               |
      | P3        | 422  | INSUFFICIENT_STOCK |
      | P99999999 | 404  | PRODUCT_NOT_FOUND  |

  # RF-02
  Scenario: Doble toque al agregar
    When envía 2 veces al mismo tiempo la solicitud de agregar 1 unidad de P1 con la misma [PS-09: Idempotency-Key]
    Then ambas respuestas son HTTP 200
    And la cantidad final de P1 es 1

  # RF-02
  Scenario: Solicitud sin autenticar
    When consulta el carrito sin credencial
    Then la respuesta es HTTP [PS-01: 401]
    And el cuerpo no contiene productos
```

```gherkin
Feature: Calcular el importe del carrito (HU-02B)

  # RF-03. Sin descuentos.
  Scenario Outline: Límite del envío gratuito
    Given un carrito con subtotal <subtotal> y sin productos en promoción
    When solicita calcular el importe
    Then la respuesta es HTTP 200
    And el IGV es <igv>, el envío es <envio> y el total es <total>

    Examples:
      | caso          | subtotal | igv   | envio | total  |
      | umbral - 0.01 | 199.99   | 36.00 | 12.00 | 247.99 |
      | umbral        | 200.00   | 36.00 | 0.00  | 236.00 |
      | umbral + 0.01 | 200.01   | 36.00 | 0.00  | 236.01 |

  # RF-03. Un solo producto participante de 100.00.
  Scenario Outline: Tope de descuento del 30%
    Given un carrito con subtotal 100.00 y una promoción de <promo>% sobre todos sus productos
    When solicita calcular el importe
    Then la respuesta es HTTP 200
    And el descuento es <descuento>, el IGV es <igv>, el envío es 12.00 y el total es <total>

    Examples: tope confirmado por el PO
      | caso          | promo | descuento | igv   | total  |
      | sin descuento | 0     | 0.00      | 18.00 | 130.00 |
      | tope - 0.01   | 29.99 | 29.99     | 12.60 | 94.61  |
      | tope          | 30    | 30.00     | 12.60 | 94.60  |
      | tope + 0.01   | 30.01 | 30.00     | 12.60 | 94.60  |

  # RF-03
  Scenario: El descuento solo afecta a productos participantes
    Given un carrito con un producto participante de 100.00 con 20% de descuento
    And un producto no participante de 150.00
    When solicita calcular el importe
    Then el subtotal es 250.00, el descuento es 20.00, el IGV es 41.40, el envío es 0.00 y el total es 271.40

  # RF-03
  Scenario: El descuento deja la compra por debajo del envío gratuito
    Given un carrito con subtotal 250.00 y descuento de 60.00
    When solicita calcular el importe
    Then el IGV es 34.20, el envío es 12.00 y el total es 236.20

  # RF-03. Descuento exacto de 14.9985 y tope exacto de 29.997.
  Scenario Outline: Redondeo del descuento
    Given un carrito con 3 unidades de un producto participante de 33.33 con <promo>% de descuento
    When solicita calcular el importe
    Then el subtotal es 99.99
    And el descuento es <descuento>
    And el IGV es <igv>, el envío es 12.00 y el total es <total>

    Examples:
      | caso                | promo | descuento | igv   | total  |
      | por debajo del tope | 15    | 15.00     | 15.30 | 112.29 |
      | limitado al 30%     | 40    | 30.00     | 12.60 | 94.59  |

  # RF-03. IGV exacto de 3.645: distingue medio hacia arriba de otros redondeos.
  Scenario: Redondeo del IGV
    Given un carrito con subtotal 20.25 y sin productos en promoción
    When solicita calcular el importe
    Then el IGV es 3.65, el envío es 12.00 y el total es 35.90

  # RF-03. El umbral se evalúa después del descuento.
  Scenario Outline: Límite del envío gratuito con descuento
    Given un carrito con subtotal 250.00 y descuento de <descuento>
    When solicita calcular el importe
    Then el IGV es <igv>, el envío es <envio> y el total es <total>

    Examples:
      | caso        | descuento | igv   | envio | total  |
      | neto 200.01 | 49.99     | 36.00 | 0.00  | 236.01 |
      | neto 200.00 | 50.00     | 36.00 | 0.00  | 236.00 |
      | neto 199.99 | 50.01     | 36.00 | 12.00 | 247.99 |

  # RF-03
  Scenario: Carrito vacío
    Given un carrito sin productos
    When solicita calcular el importe
    Then la respuesta es HTTP 200
    And subtotal, descuento, IGV, envío y total son [PS-01: 0.00]
```

**Criterio para reemplazar CA-05 en la HU**

> Cuando el cliente solicita calcular el importe de su carrito, el sistema calcula el subtotal y aplica los descuentos únicamente a los productos participantes, con un máximo del 30% del subtotal del pedido. Si el subtotal menos el descuento es igual o superior a S/ 200.00, sin considerar el IGV, el envío es gratuito; si es inferior, cuesta S/ 12.00. El sistema suma el IGV del 18% sobre los productos después del descuento, sin aplicarlo al envío, y lo muestra en una línea aparte. El descuento total y el IGV total se redondean a 2 decimales, medio hacia arriba. Los importes se muestran en soles.

Detalle a tener en cuenta: al redondear, el descuento puede superar el 30% exacto por menos de un céntimo. Por ejemplo, el 30% de 99.99 es 29.997 y se aplica 30.00.

**Resolver antes del Sprint:** HU-02A, PS-01, PS-09 y PS-14; HU-02B, PS-01 y PS-14.

---

# HU-03: Generación y consulta de pedidos

## Paso 1: INVEST

| Criterio | Nota | Comentario |
|---|---|---|
| Independent | 3 | Depende del carrito y de su cálculo |
| Negotiable | 4 | No impone una solución |
| Valuable | 5 | Completa la compra |
| Estimable | 3 | Faltan los estados, el control de concurrencia y saber si incluye el pago |
| Small | 3 | Une generación (RF-04, RF-05) y consulta (RF-06) |
| Testable | 3 | CA-04 es muy buena base; "importe total", "estado correspondiente" y el efecto sobre el stock no tienen resultado exacto |

## Paso 2: Vacíos y ambigüedades

| ID Hallazgo | Severidad | Categoría de Defecto | Criterio Original Afectado | Riesgo en Producción / Impacto | Regla o RF Omitido |
|---|---|---|---|---|---|
| H3-01 | Alta | Concurrencia | CA-02 | Verificar el stock no basta: dos clientes pueden verificar a la vez y comprar la última unidad. Ningún CA exige descontarlo | RF-04, KPI de inventario, actualización de stock; PS-12 |
| H3-02 | Alta | Ambigüedad / regla inexacta | CA-01: "importe total" >= S/ 20.00 | Si incluye el envío, se aceptan compras desde S/ 8.00 | Importe mínimo; PS-02 |
| H3-03 | Alta | Concurrencia e idempotencia | CA-04 | No define la respuesta al reintento, las solicitudes simultáneas ni quién crea el identificador. Si cada toque genera uno nuevo, se duplica el pedido | RF-05; PS-09 |
| H3-04 | Alta | Flujos omitidos | CA-03: "los importes" | Si el precio cambia entre el carrito y el pedido, el cliente paga un importe distinto del que vio | RF-03, problema 1.2; PS-08 |
| H3-05 | Alta | Seguridad | CA-05 | No limita la consulta a los pedidos propios: expone datos personales y compras de otros clientes | RF-06; PS-14 |
| H3-06 | Media | Ambigüedad / regla inexacta | CA-03 y CA-05: "estado correspondiente" | No hay lista de estados ni transiciones. El caso de negocio menciona un "importe cobrado", pero no hay RF de pago | RF-04, RF-06; PS-10, PS-11 |
| H3-07 | Media | Flujos omitidos | CA-05 | Falta la consulta del historial, incluida en el RF y en el alcance | RF-06; PS-15 |
| H3-08 | Media | Flujos omitidos | CA-03 | No dice qué ocurre si falla a mitad del registro: pedido incompleto o stock descontado sin pedido | RF-04, problema 1.2; PS-12 |
| H3-09 | Media | Flujos omitidos | CA-03 | No indica si el carrito se vacía; si no, es fácil repetir la compra | RF-05; PS-13 |

## Paso 3: Preguntas "Three Amigos"

**Product Owner**
1. ¿El mínimo de S/ 20.00 se evalúa sin el envío y después de los descuentos? **Respuesta: se evalúa antes del descuento y sin IGV.** Cierra H3-02 y PS-02.
2. ¿Qué estados tiene un pedido, cuál es el inicial y en qué momento interviene el pago? **Respuesta parcial: el pago queda fuera de este módulo** (cierra PS-11) **y el estado inicial es `PENDIENTE`.** Los únicos estados son `PENDIENTE`, `CONFIRMADO` y `CANCELADO` (cierra PS-10). Falta quién confirma el pedido (PS-18).

**Tech Lead**
1. ¿Cómo se garantiza que el pedido y el descuento de stock se guarden juntos, y que dos clientes no compren la misma última unidad?
2. ¿Quién genera el identificador de solicitud, cuánto tiempo se conserva y qué se devuelve ante un reintento con el mismo identificador y distinto contenido?

## Paso 4: Historia mejorada

**Como** cliente de ShopNow,
**quiero** generar un pedido desde mi carrito y consultar mis pedidos,
**para** completar mi compra al precio que vi y seguir su estado.

**Reglas y restricciones**
- El carrito debe tener al menos un producto y `subtotal >= 20.00`, antes del descuento y sin IGV ni envío (RF-04).
- Antes de crear el pedido se verifican de nuevo stock, cantidades (máximo 5), precios y descuentos (RF-03, RF-04).
- El pedido y la reserva de stock se guardan en una sola transacción: ocurren los dos o ninguno. En los escenarios, "stock" es el stock disponible, ya sin las unidades reservadas.
- El stock nunca es negativo (KPI de inventario).
- La solicitud envía `expectedTotal`, el total que vio el cliente. Si difiere del total vigente, se avisa al cliente, no se crea el pedido y el carrito se conserva. El cliente debe confirmar de nuevo con el total actualizado.
- El pedido guarda subtotal, descuento, IGV, envío y total, calculados con las reglas de HU-02. No cambian aunque después cambie el catálogo.
- Idempotencia (RF-05): `[PS-09: cabecera Idempotency-Key]`, creada una vez por intento de compra. La misma clave con los mismos datos devuelve el mismo pedido; con datos distintos, la solicitud se rechaza.
- El pago queda fuera de alcance: generar un pedido no cobra ni valida un medio de pago.
- Estados: `PENDIENTE`, `CONFIRMADO` y `CANCELADO`. Solo se permite pasar de `PENDIENTE` a uno de los otros dos, que son finales.
- Estado inicial: `PENDIENTE`. La confirmación ocurre después `[PS-18: desde el sistema de pago]`. Al cumplirse 30 minutos desde la creación sin confirmarse, el pedido pasa a `CANCELADO` y devuelve el stock una sola vez. El carrito se vacía al crear el pedido, en la misma transacción, y no se restaura si el pedido se cancela.
- El cliente solo consulta sus propios pedidos `[PS-14]` (RF-06).
- La fecha de creación incluye huso horario, por ejemplo `2026-12-15T10:30:00-05:00`.
- Tiempo de respuesta máximo: 2 segundos (KPI).

```gherkin
Feature: Generar pedidos

  Background:
    Given un cliente autenticado
    And el producto P1 cuesta 50.00, no tiene promoción y tiene stock 10
    And cada solicitud de pedido envía el expectedTotal vigente, salvo que el escenario indique otro valor

  # RF-03, RF-04
  Scenario: Pedido correcto
    Given el carrito contiene 2 unidades de P1
    When envía POST [PS-01: /orders] con [PS-09: Idempotency-Key] "K1"
    Then la respuesta es HTTP 201 en 2 segundos o menos
    And el pedido tiene un identificador único y los datos del cliente
    And contiene 2 unidades de P1 a 50.00
    And el subtotal es 100.00, el descuento es 0.00, el IGV es 18.00, el envío es 12.00 y el total es 130.00
    And el estado es "PENDIENTE"
    And el stock de P1 es 8
    And el carrito está vacío

  # RF-04. No existe un importe máximo en el caso de negocio.
  Scenario Outline: Importe mínimo de compra
    Given un carrito con stock suficiente, subtotal <subtotal> y descuento <descuento>
    When genera el pedido
    Then la respuesta es HTTP <http>
    And el resultado es "<resultado>"

    Examples: base confirmada por el PO; códigos de [PS-01]
      | caso                        | subtotal | descuento | http | resultado                   |
      | el envío no cuenta          | 8.00     | 0.00      | 422  | code = MINIMUM_NOT_REACHED  |
      | mínimo - 0.01               | 19.99    | 0.00      | 422  | code = MINIMUM_NOT_REACHED  |
      | mínimo                      | 20.00    | 0.00      | 201  | total = 35.60               |
      | mínimo + 0.01               | 20.01    | 0.00      | 201  | total = 35.61               |
      | mínimo con descuento de 30% | 20.00    | 6.00      | 201  | total = 28.52               |

  # RF-04
  Scenario: Carrito vacío
    Given el carrito no contiene productos
    When genera el pedido
    Then la respuesta es HTTP [PS-01: 422]
    And "code" es [PS-01: "EMPTY_CART"]
    And no se crea ningún pedido

  # RF-04
  Scenario Outline: El stock cambia después de llenar el carrito
    Given el carrito contiene 5 unidades de P1
    And el stock de P1 pasa a ser <stock>
    When genera el pedido
    Then la respuesta es HTTP <http>
    And el stock final de P1 es <final>

    Examples: código 409 propuesto en [PS-01]
      | caso             | stock | http | final |
      | insuficiente - 1 | 4     | 409  | 4     |
      | exacto           | 5     | 201  | 0     |

  # RF-04
  Scenario: Un producto sin stock impide todo el pedido
    Given el carrito contiene 2 unidades de P1 y 1 unidad de P2
    And el stock de P2 pasa a ser 0
    When genera el pedido
    Then la respuesta es HTTP [PS-01: 409] con code [PS-01: "INSUFFICIENT_STOCK"]
    And no se crea ningún pedido
    And el stock de P1 sigue siendo 10

  # RF-03, problema 1.2. Los totales incluyen IGV y envío.
  Scenario Outline: El precio cambia antes de confirmar
    Given el carrito contiene 2 unidades de P1 y el cliente vio un total de 130.00
    And el precio de P1 cambia a <precio>
    When genera el pedido con expectedTotal "130.00" y la clave "K4"
    Then la respuesta es HTTP 409 con code "PRICE_CHANGED"
    And no se crea ningún pedido
    And el stock de P1 sigue siendo 10
    And el carrito conserva 2 unidades de P1 con precio unitario <precio>
    When genera el pedido con expectedTotal "<nuevo>" y la clave "K5"
    Then la respuesta es HTTP 201
    And el total del pedido es <nuevo>

    Examples:
      | caso | precio | nuevo  |
      | sube | 60.00  | 153.60 |
      | baja | 40.00  | 106.40 |

  # RF-04, KPI de inventario
  Scenario: Dos clientes compran la última unidad
    Given el stock de P1 es 1
    And los clientes A y B tienen cada uno 1 unidad de P1 en su carrito
    When ambos generan su pedido al mismo tiempo
    Then exactamente 1 respuesta es HTTP 201
    And la otra es HTTP [PS-01: 409] con code [PS-01: "INSUFFICIENT_STOCK"]
    And el stock final de P1 es 0

  # RF-05
  Scenario: Doble toque al confirmar
    Given el carrito contiene 2 unidades de P1
    When envía al mismo tiempo 2 POST [PS-01: /orders] con la misma clave "K2"
    Then una respuesta es HTTP 201 y la otra es HTTP [PS-09: 200]
    And ambas tienen el mismo identificador de pedido
    And existe exactamente 1 pedido
    And el stock de P1 es 8

  # RF-05. El carrito vacío evita repetir la compra aunque cambie la clave.
  Scenario: Nuevo intento con otra clave después de crear el pedido
    Given el carrito contenía 2 unidades de P1 y el cliente creó un pedido con la clave "K6"
    When genera otro pedido con la clave "K7"
    Then la respuesta es HTTP [PS-01: 422] con code [PS-01: "EMPTY_CART"]
    And existe exactamente 1 pedido
    And el stock de P1 es 8

  # RF-05
  @requiere-simular-fallo
  Scenario: Reintento después de perder la respuesta
    Given el carrito contiene 2 unidades de P1
    And el servidor creó el pedido con la clave "K3", pero el cliente no recibió la respuesta
    When el cliente reintenta con la clave "K3"
    Then la respuesta es HTTP [PS-09: 200] con el pedido creado originalmente
    And existe exactamente 1 pedido
    And el stock de P1 es 8

  # RF-04. Requiere poder adelantar el reloj en el ambiente de pruebas.
  @requiere-controlar-reloj
  Scenario Outline: Plazo de un pedido pendiente
    Given el cliente creó un pedido con 2 unidades de P1 y el stock de P1 pasó de 10 a 8
    And el pedido no se ha confirmado
    When transcurren <tiempo> desde su creación
    Then el estado del pedido es "<estado>"
    And el stock de P1 es <stock>

    Examples:
      | caso         | tiempo      | estado    | stock |
      | límite - 1 s | 29 min 59 s | PENDIENTE | 8     |
      | límite       | 30 min 0 s  | CANCELADO | 10    |
      | límite + 1 s | 30 min 1 s  | CANCELADO | 10    |

  # RF-04. La forma de confirmar depende de PS-18; el efecto esperado no.
  @requiere-controlar-reloj
  Scenario: Un pedido confirmado a tiempo no se cancela
    Given el cliente creó un pedido con 2 unidades de P1 y el stock de P1 pasó de 10 a 8
    And el pedido se confirmó a los 29 min 59 s
    When transcurren 30 min 1 s desde su creación
    Then el estado del pedido es "CONFIRMADO"
    And el stock de P1 es 8

  # RF-04, RF-05
  @requiere-controlar-reloj
  Scenario: Un pedido cancelado devuelve el stock una sola vez
    Given un pedido con 2 unidades de P1 se canceló por vencimiento y el stock de P1 volvió a 10
    When el proceso de vencimiento se ejecuta de nuevo
    Then el estado del pedido es "CANCELADO"
    And el stock de P1 es 10

  # RF-04
  @requiere-simular-fallo
  Scenario: Fallo a mitad del registro
    Given el carrito contiene 2 unidades de P1
    And la base de datos falla después de reservar el stock y antes de guardar el pedido
    When genera el pedido
    Then la respuesta es HTTP [PS-01: 500]
    And no existe ningún pedido
    And el stock de P1 es 10
    And el carrito conserva 2 unidades de P1
```

```gherkin
Feature: Consultar pedidos

  Background:
    Given el cliente A tiene el pedido O1 y después creó el pedido O2
    And el cliente B tiene el pedido O3
    And no existe el pedido "00000000-0000-4000-8000-000000000000"

  # RF-06
  Scenario: Detalle de un pedido propio
    When A consulta GET [PS-01: /orders/O1]
    Then la respuesta es HTTP 200
    And incluye identificador, fecha de creación, productos, cantidades, importe total y estado
    And el importe total es igual al registrado al crear el pedido

  # RF-06
  Scenario Outline: Pedido no disponible para el cliente
    When A consulta GET [PS-01: /orders/<pedido>]
    Then la respuesta es HTTP [PS-14: 404]
    And "code" es [PS-01: "ORDER_NOT_FOUND"]

    Examples:
      | caso             | pedido    |
      | inexistente      | 00000000-0000-4000-8000-000000000000 |
      | de otro cliente  | O3        |

  # RF-06
  Scenario: Consulta sin autenticar
    When se consulta GET [PS-01: /orders/O1] sin credencial
    Then la respuesta es HTTP [PS-01: 401]
    And el cuerpo no contiene datos del pedido
```

**Criterio para reemplazar CA-01 en la HU**

> Cuando el cliente genera un pedido, el sistema valida que el carrito tenga al menos un producto y que el subtotal, antes del descuento y sin considerar el IGV ni el envío, sea igual o superior a S/ 20.00.

**Criterio para reemplazar CA-02 en la HU**

> Al crear el pedido, el sistema verifica que todos los productos tengan stock suficiente y reserva las cantidades solicitadas en la misma operación. Si falta stock de algún producto, no crea el pedido ni reserva ninguna unidad.

**Criterio para reemplazar CA-03 en la HU**

> Cuando el pedido cumple todas las validaciones, el sistema lo registra en estado `PENDIENTE` con un identificador único, los datos del cliente, los productos, las cantidades y el desglose de importes: subtotal, descuento, IGV, envío y total.

**Criterio nuevo para añadir a la HU (CA-06)**

> Cuando el importe total vigente difiere del que vio el cliente, por un cambio de precio o de descuento, el sistema le avisa, no crea el pedido, no modifica el stock y conserva el carrito. El cliente puede confirmar de nuevo con el importe actualizado.

**Criterio nuevo para añadir a la HU (CA-07)**

> Cuando un pedido cumple 30 minutos en estado `PENDIENTE` sin confirmarse, el sistema lo cambia a `CANCELADO` y devuelve al stock las unidades reservadas, una sola vez.

**Criterio nuevo para añadir a la HU (CA-08)**

> Cuando el sistema crea el pedido, vacía el carrito del cliente. Si el pedido se cancela después, el carrito no se restaura. Si el pedido no llega a crearse, el carrito se conserva.

**Resolver antes del Sprint:** PS-01, PS-09, PS-14, PS-16 y PS-18.

---

# HU-04: Consulta del historial de pedidos

Historia nueva. Cubre la parte de RF-06 que faltaba en HU-03; el detalle de un pedido sigue en HU-03.

**Como** cliente de ShopNow,
**quiero** consultar la lista de mis pedidos, del más reciente al más antiguo,
**para** encontrar una compra y conocer su estado sin recordar su identificador.

**Reglas y restricciones**
- Muestra todos los pedidos del cliente autenticado, en cualquier estado, incluidos los cancelados (RF-06).
- El cliente se obtiene de la credencial, nunca de un parámetro `[PS-14]`.
- Cada pedido incluye identificador, fecha de creación, productos, importe total y estado.
- Orden: fecha de creación descendente.
- Tamaño de página: 5 pedidos. La primera página es la 1.
- Tiempo de respuesta máximo: 2 segundos (KPI), medido como `[PS-16: p95]`.
- Es solo lectura: no requiere `idempotency_key`.

**Criterios de aceptación**

| ID | Criterio |
|---|---|
| CA-01 | Cuando el cliente consulta su historial, el sistema retorna HTTP 200 con sus pedidos, del más reciente al más antiguo. Cada uno incluye identificador, fecha de creación, productos, importe total y estado. |
| CA-02 | Cuando el cliente no tiene pedidos, el sistema retorna HTTP 200 y una lista vacía. |
| CA-03 | El historial no incluye pedidos de otros clientes. |
| CA-04 | El sistema retorna un máximo de 5 pedidos por página. Una página menor que 1 retorna HTTP 400; una posterior a la última, HTTP 200 y una lista vacía. |
| CA-05 | Cuando la solicitud no tiene una credencial válida, el sistema retorna HTTP 401. |

```gherkin
Feature: Consultar el historial de pedidos

  Background:
    Given el cliente A creó el pedido O1, que venció y está "CANCELADO"
    And después creó el pedido O2, que está "PENDIENTE"
    And el cliente B tiene el pedido O3
    And el cliente C no tiene pedidos

  # RF-06
  Scenario: Historial propio en orden descendente
    When A consulta GET /orders
    Then la respuesta es HTTP 200 en 2 segundos o menos
    And "items" contiene exactamente O2 y O1, en ese orden
    And el estado de O2 es "PENDIENTE" y el de O1 es "CANCELADO"
    And cada pedido incluye id, createdAt, items, amounts y status

  # RF-06
  Scenario: Cliente sin pedidos
    When C consulta GET /orders
    Then la respuesta es HTTP 200
    And "items" es []
    And totalItems es 0 y totalPages es 0

  # RF-06
  Scenario Outline: Límites de la paginación
    Given un cliente con 11 pedidos
    When consulta GET /orders con page=<page>
    Then la respuesta es HTTP <http>
    And el resultado es "<resultado>"

    Examples:
      | caso        | page | http | resultado                |
      | mínimo - 1  | 0    | 400  | code = INVALID_PARAMETER |
      | mínimo      | 1    | 200  | 5 pedidos                |
      | última      | 3    | 200  | 1 pedido                 |
      | última + 1  | 4    | 200  | 0 pedidos                |
      | no numérico | abc  | 400  | code = INVALID_PARAMETER |

  # RF-06
  Scenario Outline: Consulta sin una credencial válida
    When se consulta GET /orders con credencial "<credencial>"
    Then la respuesta es HTTP [PS-01: 401] con code [PS-01: "UNAUTHORIZED"]
    And el cuerpo no contiene "items"

    Examples:
      | credencial |
      | ausente    |
      | alterada   |

  # RF-06
  @requiere-simular-fallo
  Scenario: Timeout y reintento
    Given el almacén de pedidos no responde
    When A consulta GET /orders
    Then la respuesta es HTTP [PS-01: 504] con code [PS-01: "TIMEOUT"]
    When el almacén se recupera y A repite la solicitud
    Then la respuesta es HTTP 200
    And "items" contiene exactamente O2 y O1, en ese orden
```

**Resolver antes del Sprint:** PS-01, PS-14 y PS-16.

---

# Trazabilidad

"Original" indica lo que cubren los criterios actuales; "Mejorada", lo que cubren los escenarios de este informe.

| Requerimiento | Prioridad | Original | Mejorada |
|---|---|---|---|
| RF-01 Catálogo | Alta | HU-01: completa | HU-01 |
| RF-02 Carrito | Alta | HU-02: parcial, falta el máximo de 5 al agregar | HU-02A |
| RF-03 Precios y descuentos | Crítica | HU-02: parcial, faltan el tope del 30% y los productos participantes | HU-02B, HU-03 |
| RF-04 Generación de pedidos | Crítica | HU-03: parcial, falta actualizar el stock | HU-03 |
| RF-05 Duplicidad | Crítica | HU-03: básica, sin concurrencia ni respuesta definida | HU-03 |
| RF-06 Consulta de pedidos | Media | HU-03: parcial, falta el historial | HU-03 (detalle), HU-04 (historial) |

La tasa de pedidos exitosos del 98% es un indicador de operación y no se valida con estos escenarios. El caso de negocio debería definir qué cuenta como pedido fallido; por ejemplo, si incluye los rechazos por falta de stock.

# Orden recomendado

1. Actualizar el caso de negocio: RF-03 con el IGV, las bases de los límites y el redondeo; y la regla de stock, que hoy lo actualiza al confirmar y no al crear el pedido.
2. Definir con el Tech Lead el contrato (PS-01), los reintentos (PS-09), cómo se confirma el pedido (PS-18) y cómo se evita que dos clientes reserven la misma unidad.
3. Añadir a las HU las siete reglas del caso de negocio que faltan.
4. Dividir HU-02 en gestión del carrito y cálculo del importe.
5. Empezar por HU-01, después HU-02A, HU-02B, HU-03 y HU-04.
