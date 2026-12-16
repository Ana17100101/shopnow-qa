# Solicitudes pendientes: ShopNow

Tres textos listos para enviar. Ninguno se ha enviado.

## 1. Para Contabilidad y Legal

**Asunto:** ShopNow: confirmar IGV, precios y envío antes de desarrollar

Necesitamos su confirmación formal de estas reglas. Con ellas se calculan los importes de todos los pedidos.

**Propuesta actual**
- Los precios de los productos se manejan sin IGV.
- El IGV del 18% se calcula sobre los productos, después de los descuentos.
- El envío cuesta S/ 12.00 y no lleva IGV. Es gratuito si el subtotal menos los descuentos es igual o superior a S/ 200.00.
- El descuento total y el IGV total se redondean a dos decimales, medio hacia arriba.

**Dos puntos que parecen contradecir la norma**

| Propuesta | Qué dice la norma | Pregunta |
|---|---|---|
| El catálogo muestra precios sin IGV | El artículo 4.1 de la Ley 29571 exige mostrar de forma destacada el precio total, con los tributos incluidos | ¿El catálogo debe mostrar el precio con IGV? |
| El envío no lleva IGV | El artículo 14 de la Ley del IGV incluye en la base imponible los cargos por servicios complementarios y los servicios proporcionados con motivo de la venta, aunque estén inafectos | ¿El envío cobrado por ShopNow debe llevar IGV? |

Esta es una lectura del equipo de QA, no una opinión legal. El texto consultado de la Ley 29571 es el publicado en 2010, por lo que debe verificarse su versión vigente.

**Ejemplo: un producto de S/ 100.00 sin IGV, sin descuento**

| Concepto | Propuesta actual | Si el envío lleva IGV |
|---|---|---|
| Producto | 100.00 | 100.00 |
| Envío | 12.00 | 12.00 |
| IGV | 18.00 | 20.16 |
| **Total** | **130.00** | **132.16** |

Si el catálogo debe incluir el IGV, este producto se mostraría a S/ 118.00.

**Necesitamos que respondan**
1. ¿El catálogo puede mostrar precios sin IGV?
2. ¿El envío lleva IGV? Si lo lleva, ¿los S/ 12.00 ya lo incluyen?
3. ¿Los límites de S/ 20.00 y S/ 200.00 pueden evaluarse sin IGV y cómo deben comunicarse al cliente?
4. ¿Es correcta la forma de redondear? El artículo 44 de la Ley 29571 prohíbe redondear precios en perjuicio del consumidor sin su aceptación.

**Fuentes**
- Ley 29571: https://www.actualidadambiental.pe/wp-content/uploads/2010/09/Ley-29571.pdf
- Ley del IGV, capítulo V, publicado por SUNAT: https://www.sunat.gob.pe/legislacion/igv/ley/capitul5.pdf

---

## 2. Para Desarrollo: revisión del contrato

**Asunto:** ShopNow: revisión del contrato API v1.6.0

Adjuntamos `ShopNow - Contrato API.yaml`. Las reglas de IGV, precios y envío están pendientes de Contabilidad y Legal, por lo que recomendamos no cerrar todavía el cálculo de importes.

**Campos obligatorios de `POST /orders`**

| Campo | Tipo y validación | Si no cumple |
|---|---|---|
| `Idempotency-Key` (cabecera) | Texto de 1 a 64 caracteres | 400 `INVALID_PARAMETER` |
| `expectedPrices` | Lista con `productId` y `unitPrice` de cada producto del carrito | 400 si falta o no coincide con los productos del carrito |
| `expectedTotal` | Texto con 2 decimales, por ejemplo `"130.00"` | 400 si falta o su formato es inválido |
| `shippingAddress.addressLine` | Texto de 1 a 150 caracteres, no solo espacios | 400 `INVALID_PARAMETER` |
| `shippingAddress.district` | Uno de los 43 distritos de Lima Metropolitana o de los 7 del Callao, escrito como en el contrato | 400 `INVALID_PARAMETER` |
| `shippingAddress.phone` | 9 dígitos; el primero es 9 | 400 `INVALID_PARAMETER` |

**Errores de negocio de `POST /orders`**

| Situación | Respuesta |
|---|---|
| Un precio, o el total por un cambio de descuento, difiere del vigente | 409 `PRICE_CHANGED`, con los precios vigentes y el importe actualizado |
| Falta stock de algún producto | 409 `INSUFFICIENT_STOCK` |
| La clave ya se usó con otros datos | 409 `IDEMPOTENCY_KEY_REUSED` |
| El cliente ya tiene un pedido `PENDIENTE` | 409 `PENDING_ORDER_EXISTS`, con el identificador de ese pedido |
| El carrito está vacío | 422 `EMPTY_CART` |
| El subtotal es menor que S/ 20.00 | 422 `MINIMUM_NOT_REACHED` |

En todos estos casos no se crea el pedido ni cambian el stock o el carrito.

**Reglas añadidas desde la versión 1.2.0**
- Si cambió un precio y también falta stock, se informa primero `PRICE_CHANGED`.
- Una `Idempotency-Key` puede reutilizarse si la solicitud falló y no se creó el pedido, también con datos corregidos.
- La clave es única por cliente y por operación.
- El envío gratuito se evalúa con el descuento ya redondeado.
- El redondeo puede superar el tope del 30% por menos de un céntimo.
- Cada cliente puede tener un solo pedido `PENDIENTE`. Se valida después de la clave y antes del carrito, también con solicitudes simultáneas.
- Solo se hacen envíos a los 43 distritos de Lima Metropolitana y a los 7 del Callao. Antes de aprobar el contrato, Desarrollo debe cotejar los nombres con la lista del INEI.
- Si el pago se inició antes de los 30 minutos, el pedido no se cancela hasta conocer su resultado. Se espera como máximo 30 minutos desde el inicio del pago.

**Por responder:** ¿`P1` y `P01` son productos distintos? El contrato admite ambos formatos.

**Por acordar con el equipo de pagos:** ¿cómo sabrá el módulo de pedidos que un pago se inició, y qué ocurre si se aprueba después de cancelar el pedido?

**Revisión pendiente**
- [ ] Abrir el contrato en Swagger Editor y corregir los errores que muestre.
- [ ] Confirmar que las rutas, los campos y los códigos se pueden implementar.
- [ ] Registrar la aprobación: nombre, fecha y versión.

---

## 3. Para Desarrollo: ambiente de pruebas

**Asunto:** ShopNow: solicitud de ambiente de pruebas

| Recurso | Qué necesitamos | Para qué casos |
|---|---|---|
| URL | Dirección base del ambiente de pruebas | Todos |
| Clientes | Dos clientes de prueba con credenciales independientes; para la prueba de carga, 50 a la vez y los necesarios para que cada pedido use uno sin pedidos pendientes | TC-029, TC-030, TC-065, TC-073, TC-091, TC-109 y PERF-01 |
| Acceso | Tokens, su duración y la forma de renovarlos | Todos los de carrito y pedidos |
| Productos | Los 22 productos de la sección 1.1 de `Casos de prueba - ShopNow.md`, con sus precios, stock, descuentos y categorías | Casos funcionales |
| Cambios de datos | Una forma de modificar precio, descuento y stock durante la prueba | TC-010, TC-051, TC-052, TC-054, TC-056, TC-092, TC-093, TC-105 a TC-107 y TC-111 |
| Pedidos | Pedidos en estado `PENDIENTE`, `CONFIRMADO` y `CANCELADO` del cliente A, con fechas distintas, y al menos uno del cliente B | TC-064 a TC-071, TC-073 a TC-082, TC-112 a TC-114 y TC-116 |
| Reloj | Una forma de adelantar la hora y ejecutar el proceso de vencimiento | TC-068 a TC-072, TC-113, TC-120 a TC-122, TC-124 y TC-125 |
| Fallos | Una forma de provocar un error de base de datos después de reservar el stock | TC-063 y TC-108 |
| Pagos | Una forma de simular el inicio, la aprobación y el rechazo de un pago | TC-120 a TC-122, TC-124 y TC-125 |
| Restauración | Una forma de volver a los datos iniciales entre casos | Todos |
| Carga | Un catálogo de 1000 productos y una ventana para ejecutar la prueba sin afectar a otros equipos | PERF-01 |

Por favor, compartan las credenciales por el gestor de contraseñas del equipo, no por correo o chat, y usen solo datos ficticios.
