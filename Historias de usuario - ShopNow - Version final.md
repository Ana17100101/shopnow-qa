# Historias de Usuario – ShopNow (versión final)

**Módulo:** Gestión de Pedidos y Compras

> **Reemplazado:** la versión vigente de las HU es `Lista de HU refinadas.txt`. Este archivo se conserva como referencia.

Reemplaza los criterios de `Historia de usuario- ShopNow.txt` con las decisiones del refinamiento. Los escenarios Gherkin están en `Auditoria HU - ShopNow.md` y el detalle técnico, en `ShopNow - Contrato API.yaml`.

**Situación:** las reglas de negocio están definidas, salvo quién confirma un pedido. Los criterios marcados con **(TL)** dependen del Tech Lead. Los códigos HTTP y de error de todas las HU son una propuesta hasta que se apruebe el contrato.

## Reglas comunes

| Regla | Definición |
|---|---|
| Moneda | Soles (S/), con 2 decimales |
| Precios | No incluyen IGV |
| Subtotal | Suma de precio × cantidad |
| Descuento | Solo productos participantes, con un máximo del 30% del subtotal del pedido |
| Neto | Subtotal menos descuento |
| IGV | 18% del neto. No se aplica al envío |
| Envío | Gratuito si el neto es >= S/ 200.00; en otro caso, S/ 12.00 |
| Total | Neto + IGV + envío |
| Redondeo | Descuento total e IGV total, cada uno una vez, a 2 decimales y medio hacia arriba |
| Importe mínimo | Subtotal >= S/ 20.00, antes del descuento y sin IGV ni envío |
| Cantidad | De 1 a 5 unidades por producto, sin superar el stock |
| Tiempo de respuesta | Máximo 2 segundos. La carga de medición está por definir **(TL)** |

**Ejemplo:** subtotal 250.00 − descuento 60.00 = neto 190.00; IGV 34.20; envío 12.00; **total S/ 236.20**.

---

## HU-01: Consulta del catálogo de productos

**Como** cliente de ShopNow,
**quiero** consultar el catálogo por páginas, filtrarlo por categoría y ver el detalle de un producto,
**para** conocer su precio, descuento y disponibilidad antes de comprar.

**Requerimiento:** RF-01

| ID | Criterio de aceptación |
|---|---|
| CA-01 | Cuando el cliente consulta el catálogo, el sistema retorna HTTP 200 con un máximo de 5 productos por página, incluidos los que no tienen stock, marcados como `AGOTADO`. Cada producto incluye identificador, nombre, descripción, precio, categoría y stock. |
| CA-02 | Cuando el cliente consulta un producto por su identificador, el sistema retorna HTTP 200 con los campos del listado y el descuento vigente, o `null` si no tiene descuento. |
| CA-03 | Cuando el cliente filtra por categoría, el sistema retorna únicamente los productos de esa categoría. Si no hay ninguno, retorna HTTP 200 y una lista vacía. |
| CA-04 | Cuando el producto no existe, el sistema retorna HTTP 404 con código `PRODUCT_NOT_FOUND`. Cuando el identificador tiene un formato inválido, retorna HTTP 400 con código `INVALID_PARAMETER`. |
| CA-05 | Cuando el catálogo no contiene productos, el sistema retorna HTTP 200 y una lista vacía. |
| CA-06 | Cuando se solicita una página menor que 1, el sistema retorna HTTP 400. Cuando se solicita una página posterior a la última, retorna HTTP 200 y una lista vacía. |

---

## HU-02: Gestión del carrito de compras

**Como** cliente de ShopNow,
**quiero** administrar los productos de mi carrito y ver el desglose de su importe,
**para** saber exactamente cuánto pagaré antes de generar el pedido.

**Requerimientos:** RF-02, RF-03

| ID | Criterio de aceptación |
|---|---|
| CA-01 | Cuando el cliente agrega un producto, el sistema valida que exista y que la cantidad resultante en el carrito no supere las 5 unidades ni el stock. Si el producto ya está en el carrito, suma las cantidades. Agregar al carrito no reserva stock. |
| CA-02 | Cuando el cliente actualiza una cantidad, el sistema valida que sea un entero de 1 a 5 y que no supere el stock. |
| CA-03 | Cuando el cliente elimina un producto, el sistema lo retira y retorna el carrito actualizado. Si el producto no está en el carrito, retorna HTTP 404 con código `CART_ITEM_NOT_FOUND`. |
| CA-04 | Cuando el cliente consulta su carrito, el sistema retorna los productos, cantidades, precios unitarios vigentes y subtotales. |
| CA-05 | Cuando el cliente solicita calcular el importe, el sistema retorna por separado subtotal, descuento, IGV, envío y total, calculados con las reglas comunes. Si el carrito está vacío, todos los importes son 0.00. |
| CA-06 | Cuando una operación se rechaza, el carrito no cambia. El sistema retorna HTTP 422 con `INVALID_QUANTITY`, `MAX_QUANTITY_EXCEEDED` o `INSUFFICIENT_STOCK`, o HTTP 404 con `PRODUCT_NOT_FOUND`, según el caso. |
| CA-07 **(TL)** | El cliente solo accede a su propio carrito. Sin una credencial válida, el sistema retorna HTTP 401. |
| CA-08 **(TL)** | Cuando la misma solicitud de agregar un producto se recibe más de una vez, por ejemplo por un doble toque, el sistema suma la cantidad una sola vez. |

---

## HU-03: Generación y consulta de pedidos

**Como** cliente de ShopNow,
**quiero** generar un pedido desde mi carrito y consultar su detalle,
**para** completar mi compra al precio que vi y conocer su estado.

**Requerimientos:** RF-04, RF-05, RF-06 (detalle)

**Fuera de alcance:** el pago, el envío y la entrega.

| Estado | Cuándo | Stock |
|---|---|---|
| `PENDIENTE` | Al crear el pedido | Reservado |
| `CONFIRMADO` | Si se confirma antes de cumplir 30 minutos | Descontado definitivamente |
| `CANCELADO` | Si cumple 30 minutos sin confirmarse | Devuelto |

`CONFIRMADO` y `CANCELADO` son estados finales.

| ID | Criterio de aceptación |
|---|---|
| CA-01 | Cuando el cliente genera un pedido, el sistema valida que el carrito tenga al menos un producto y que el subtotal, antes del descuento y sin considerar el IGV ni el envío, sea igual o superior a S/ 20.00. Si no, retorna HTTP 422 con `EMPTY_CART` o `MINIMUM_NOT_REACHED`. |
| CA-02 | Al crear el pedido, el sistema verifica que todos los productos tengan stock suficiente y reserva las cantidades en la misma operación. Si falta stock de algún producto, retorna HTTP 409 con `INSUFFICIENT_STOCK`, no crea el pedido ni reserva ninguna unidad. |
| CA-03 | Cuando el pedido cumple todas las validaciones, el sistema retorna HTTP 201 y lo registra en estado `PENDIENTE` con un identificador único, los datos del cliente, los productos, las cantidades y el desglose de importes: subtotal, descuento, IGV, envío y total. |
| CA-04 **(TL)** | Cuando el cliente reintenta con el mismo identificador de solicitud y los mismos datos, incluso al mismo tiempo, el sistema retorna el pedido original. No crea un segundo pedido ni reserva más stock. Si los datos son distintos, retorna HTTP 409 con `IDEMPOTENCY_KEY_REUSED` y no realiza ningún cambio. |
| CA-05 **(TL)** | Cuando el cliente consulta un pedido propio por su identificador, el sistema retorna fecha de creación, productos, cantidades, importes y estado. Si el pedido no existe o es de otro cliente, retorna HTTP 404 con `ORDER_NOT_FOUND`. Sin una credencial válida, retorna HTTP 401. |
| CA-06 | Cuando el importe total vigente difiere del que vio el cliente, por un cambio de precio o de descuento, el sistema retorna HTTP 409 con `PRICE_CHANGED`, no crea el pedido, no modifica el stock y conserva el carrito. El cliente puede confirmar de nuevo con el importe actualizado. |
| CA-07 | Cuando un pedido cumple 30 minutos en estado `PENDIENTE` sin confirmarse, el sistema lo cambia a `CANCELADO` y devuelve al stock las unidades reservadas, una sola vez. |
| CA-08 | Cuando el sistema crea el pedido, vacía el carrito del cliente. Si el pedido se cancela después, el carrito no se restaura. Si el pedido no llega a crearse, el carrito se conserva. |

**Pendiente (PO y TL):** quién confirma el pedido, por qué medio, y qué ocurre si la confirmación llega al vencer el plazo. Al definirlo, hará falta un criterio nuevo y una operación en el contrato.

---

## HU-04: Consulta del historial de pedidos

**Como** cliente de ShopNow,
**quiero** consultar la lista de mis pedidos, del más reciente al más antiguo,
**para** encontrar una compra y conocer su estado sin recordar su identificador.

**Requerimiento:** RF-06 (historial)

| ID | Criterio de aceptación |
|---|---|
| CA-01 | Cuando el cliente consulta su historial, el sistema retorna HTTP 200 con sus pedidos en cualquier estado, del más reciente al más antiguo. Cada uno incluye identificador, fecha de creación, productos, importe total y estado. |
| CA-02 | Cuando el cliente no tiene pedidos, el sistema retorna HTTP 200 y una lista vacía. |
| CA-03 **(TL)** | El historial no incluye pedidos de otros clientes. |
| CA-04 | El sistema retorna un máximo de 5 pedidos por página. Una página menor que 1 retorna HTTP 400; una posterior a la última, HTTP 200 y una lista vacía. |
| CA-05 **(TL)** | Cuando la solicitud no tiene una credencial válida, el sistema retorna HTTP 401. |

---

## Pendientes antes del Sprint

| N.º | Responsable | Pendiente | HU |
|---|---|---|---|
| 1 | Tech Lead | Aprobar el contrato: rutas, campos, identificadores y códigos de error | Todas |
| 2 | PO y Tech Lead | Definir quién confirma el pedido y qué pasa si coincide con el vencimiento | HU-03 |
| 3 | Tech Lead | Confirmar el comportamiento de los reintentos y del doble toque | HU-02, HU-03 |
| 4 | Tech Lead | Confirmar el acceso restringido a los datos propios | HU-02, HU-03, HU-04 |
| 5 | Tech Lead | Definir la carga y la cantidad de productos para medir los 2 segundos | Todas |
| 6 | Contabilidad | Validar que el envío no lleve IGV y la forma de redondear | HU-02, HU-03 |
| 7 | Área legal | Validar que el catálogo pueda mostrar precios sin IGV | HU-01 |
| 8 | Product Owner | Actualizar el caso de negocio: IGV y redondeo en RF-03, y reserva de stock al crear el pedido | HU-02, HU-03 |

**Supuestos por validar con el PO**
- También se avisa al cliente cuando el precio baja (HU-03, CA-06).
- El carrito no se restaura si el pedido se cancela (HU-03, CA-08).
- El historial incluye los pedidos cancelados (HU-04, CA-01).
