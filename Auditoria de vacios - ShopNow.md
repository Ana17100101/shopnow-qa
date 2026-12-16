# Auditoría de vacíos y casos límite: ShopNow

Se revisó `Lista de HU refinadas.txt` (5 historias, 51 criterios) junto con el contrato API v1.2.0, vigente al hacer la auditoría, y el caso de negocio. Solo se incluyen los vacíos nuevos: no se repiten las decisiones ya tomadas ni lo que cubren los 111 casos o las sesiones exploratorias.

## 1. Diagnóstico

**Nivel de madurez para QA: requiere aclaraciones.** El catálogo, el carrito y el cálculo pueden avanzar, salvo lo que depende del IGV. Antes de cerrar la creación y el vencimiento de pedidos, queda por definir con el equipo de pagos qué ocurre si un pago se aprueba después de cancelar el pedido. Las cuatro omisiones de severidad alta ya están resueltas.

### INVEST: criterios que fallan

| Historia | Criterio | Motivo |
|---|---|---|
| HU-03 | Pequeña | Tiene 19 criterios y reúne creación, reintentos, vencimiento, dirección y consulta. Conviene evaluar si se divide |
| HU-03 | Comprobable | AC-11 pide respetar "las transiciones permitidas", pero no las enumera |
| HU-03 | Independiente | El estado `CONFIRMADO` depende del módulo de pagos |

### Ambigüedades

| Severidad | Cita | Qué falta |
|---|---|---|
| Media | HU-03 AC-11: "respetando las transiciones permitidas" | La lista de cambios permitidos. Por ejemplo, si un pedido `CONFIRMADO` puede pasar a `CANCELADO` |
| Media | HU-03 AC-12: "cancelarlo automáticamente" | Cuánto puede tardar la cancelación después de los 30 minutos. TC-069 la exige justo al cumplirse |
| Media | Consideración 1: "aprobado por el Tech Lead" | El contrato v1.6.0 contiene reglas nuevas y su aprobación no está registrada |
| Baja | HU-04 AC-3: "información principal de cada pedido, incluyendo" | Si la lista de datos está completa o es solo un ejemplo |

### Omisiones

| ID | Severidad | Historia | Vacío | Riesgo si no se define |
|---|---|---|---|---|
| OM-01 | Alta | HU-03 | **Resuelto:** cada cliente puede tener un solo pedido `PENDIENTE` (HU-03 AC-20, TC-112 a TC-115) | — |
| OM-02 | Alta | HU-02A, HU-03 | **Resuelto:** el máximo de 5 unidades se aplica por pedido (HU-02A AC-08, TC-116) | — |
| OM-03 | Alta | HU-03 | **Resuelto:** solo se envía a Lima Metropolitana y al Callao, con el distrito elegido de una lista (HU-03 AC-21, TC-117 a TC-119 y TC-123) | — |
| OM-04 | Alta | HU-03 | **Resuelto:** si el pago se inició a tiempo, se espera su resultado un máximo de 30 minutos desde su inicio (HU-03 AC-22, TC-120 a TC-122, TC-124 y TC-125) | — |
| OM-05 | Media | HU-03 | El cliente no puede cancelar un pedido ni corregir su dirección | Si se equivoca, debe esperar 30 minutos y volver a llenar el carrito |
| OM-06 | Media | HU-03 | No se define si se avisa al cliente del límite de 30 minutos ni de la cancelación. El contrato incluye `expiresAt`, pero ninguna HU lo menciona | El cliente pierde su pedido sin saber por qué |
| OM-07 | Media | HU-02A, HU-03 | No se define qué ocurre si un producto se retira del catálogo mientras está en un carrito | El carrito o el pedido podrían fallar sin una respuesta prevista |
| OM-08 | Media | HU-02A, HU-03 | El carrito no avisa si un producto se quedó sin stock, y el error al crear el pedido no indica cuál es | El cliente no sabe qué producto debe cambiar |
| OM-09 | Media | HU-02B | No se define cuándo empieza y termina un descuento, ni si un producto puede tener varios a la vez | Descuentos aplicados fuera de fecha o acumulados por error |
| OM-10 | Media | HU-02A | No se define cuánto dura un carrito ni cuántos productos distintos admite | Carritos abandonados sin límite y consultas lentas |
| OM-11 | Media | HU-03 | No se define si se pedirán datos para la boleta o la factura, ni en qué módulo | Habría que cambiar el pedido cuando se desarrolle el pago |
| OM-12 | Media | HU-03, HU-04 | No se define cuánto tiempo se conservan la dirección y el teléfono, ni quién puede verlos | Exposición de datos personales. Legal debe confirmar qué obligaciones aplican |
| OM-13 | Baja | HU-01, HU-02A | El listado y las líneas del carrito no muestran el descuento; solo aparece en el detalle y en el importe total | El cliente no ve qué productos están en promoción |
| OM-14 | Baja | HU-03 | No se guarda la fecha ni el motivo de una cancelación | Soporte no puede explicar qué ocurrió con un pedido |

## 2. Escenarios alternativos

| ID | Escenario | Disparador | Comportamiento por definir |
|---|---|---|---|
| ALT-01 | El cliente descubre un error en la dirección | Ya creó el pedido y está `PENDIENTE` | ¿Puede corregirlo, cancelarlo o debe esperar? (OM-05) |
| ALT-02 | El pago se aprueba después de cancelar el pedido | Pasaron más de 30 minutos desde el inicio del pago | **Por definir con el equipo de pagos.** Propuesta: devolver el dinero al cliente |
| ALT-03 | El stock baja con el producto en el carrito | Hay 3 unidades en el carrito y quedan 2 | ¿El carrito avisa, ajusta la cantidad o no hace nada? (OM-08) |
| ALT-04 | Se retira un producto que está en un carrito | Operaciones lo desactiva | ¿Se quita del carrito o se muestra como no disponible? (OM-07) |
| ALT-05 | El proceso de vencimiento se detiene | Una caída de 2 horas | Al reanudarse, ¿los pedidos atrasados se cancelan de inmediato? ¿Podían pagarse mientras tanto? |
| ALT-06 | El cliente vuelve después de varios días | Dejó productos en el carrito | ¿El carrito se conserva? ¿Durante cuánto tiempo? (OM-10) |
| ALT-07 | La aplicación se cierra y pierde la clave de la solicitud | El pedido se creó, pero la respuesta no llegó | **Resuelto mientras el pedido esté `PENDIENTE`:** al reintentar con otra clave recibe `PENDING_ORDER_EXISTS` con el identificador de su pedido |

## 3. Casos límite

| ID | Severidad | Categoría | Caso concreto | Datos o condición | Riesgo |
|---|---|---|---|---|---|
| EC-01 | Baja | Valores límite | Superar 5 unidades con dos pedidos | Pedido 1: P01×5, ya `CONFIRMADO`. Pedido 2: P01×5 | **Resuelto:** está permitido (TC-116) |
| EC-02 | Media | Valores límite | Carrito con muchos productos distintos | 1, 50 y 1000 productos | Respuestas de más de 2 segundos |
| EC-03 | Baja | Valores límite | Descuento que se redondea a cero | 0.01% sobre S/ 20.00 es 0.002 | Se anuncia una promoción que no descuenta nada |
| EC-04 | Alta | Concurrencia | Inicio del pago y vencimiento en el mismo instante | El pago se inicia a los 30 min 0 s | Según HU-03 AC-22, ya es tarde y el pedido se cancela. El módulo de pagos debe rechazar ese pago |
| EC-05 | Alta | Concurrencia | Reposición manual de stock mientras se crean pedidos | Operaciones fija el stock de P01 en 10 mientras se reservan 2 | La reserva se pierde y se vende de más |
| EC-06 | Media | Tiempo | Fin de una promoción a medianoche | Termina a las 23:59:59, hora de Perú; el servidor usa UTC | El descuento termina 5 horas antes o después |
| EC-07 | Media | Tiempo | Consulta de un pedido vencido antes de que se ejecute la cancelación | A los 30 min 1 s, con el proceso aún sin ejecutar | Se muestra como `PENDIENTE` y el cliente intenta pagarlo |
| EC-08 | Baja | Datos | Distrito que existe en más de una ciudad | `district` igual a `Miraflores` | **Resuelto:** siempre es el de Lima. La pantalla debe indicar que solo se envía a Lima Metropolitana y al Callao |
| EC-09 | Media | Datos | Distrito que no existe | `district` igual a `Distrito Falso` | **Resuelto:** se rechaza con un 400, como en TC-117 |
| EC-10 | Baja | Datos | Celular con prefijo o espacios | `+51 987654321` y `987 654 321` | Se rechazan números válidos que el cliente pegó desde sus contactos |
| EC-11 | Media | Red y dispositivo | La aplicación se cierra antes de recibir la respuesta | El reintento usa otra clave | **Resuelto mientras el pedido esté `PENDIENTE`:** el error indica qué pedido ya existe |
| EC-12 | Media | Seguridad | Reserva de stock desde varias cuentas | 20 cuentas con un pedido `PENDIENTE` de P01 cada una | El límite por cliente no evita este caso: el producto aparece agotado para los demás |

El acceso a datos ajenos, los tokens alterados y los caracteres especiales en la dirección ya están cubiertos: TC-065, HYP-18, HYP-20 y HYP-21.

## 4. Preguntas

### Para el Product Owner, por prioridad
La última columna es una propuesta de QA, no una decisión.

| N.º | Pregunta | Resuelve | Propuesta |
|---|---|---|---|
| 1 | ¿Se limita la cantidad de pedidos `PENDIENTE` por cliente? | OM-01 | **Respondida: sí, uno a la vez** |
| 2 | ¿El máximo de 5 unidades se aplica solo por pedido? | OM-02, EC-01 | **Respondida: sí, por pedido** |
| 3 | ¿A qué zonas se envía por S/ 12? | OM-03 | **Respondida: a Lima Metropolitana y al Callao** |
| 4 | ¿Se añaden provincia y departamento a la dirección? | OM-03, EC-08, EC-09 | **Ya no hace falta:** el distrito se elige de una lista |
| 5 | Si el pago empezó a tiempo, ¿se espera su resultado antes de cancelar el pedido? | OM-04, EC-04 | **Respondida: sí, un máximo de 30 minutos desde el inicio del pago** |
| 6 | ¿El cliente puede cancelar un pedido `PENDIENTE`? | OM-05, ALT-01 | Sí |
| 7 | ¿Se avisa al cliente del límite de 30 minutos y de la cancelación? | OM-06 | Sí |
| 8 | ¿El error por falta de stock debe indicar qué producto falta y cuántas unidades quedan? | OM-08, ALT-03 | Sí |
| 9 | ¿Un producto retirado se muestra en el carrito como no disponible? | OM-07, ALT-04 | Sí, hasta que el cliente lo quite |
| 10 | ¿Un producto puede tener más de un descuento a la vez? | OM-09 | No |
| 11 | ¿El carrito vence? | OM-10, ALT-06 | Sí, a los 30 días |
| 12 | ¿Los datos para boleta o factura se pedirán en el módulo de pagos? | OM-11 | Sí |
| 13 | ¿Un pedido `CONFIRMADO` puede cancelarse? | HU-03 AC-11 | Definirlo con el módulo de pagos |
| 14 | ¿El carrito tiene un máximo de productos distintos? | OM-10, EC-02 | Sí, 50 |
| 15 | ¿El listado y el carrito muestran el descuento de cada producto? | OM-13 | Sí |
| 16 | ¿Se guardan la fecha y el motivo de cada cancelación? | OM-14 | Sí |
| 17 | ¿Se aceptan celulares con `+51` o con espacios? | EC-10 | Sí, y se guardan solo los 9 dígitos |
| 18 | ¿Se permite un descuento que, al redondearse, resulta en S/ 0.00? | EC-03 | No: no se publica la promoción |

### Para el Tech Lead
1. ¿Cuánto puede tardar la cancelación después de los 30 minutos? (EC-07, ALT-05)
2. ¿Cómo se repone stock sin borrar las reservas activas? (EC-05)
3. ¿En qué zona horaria se evalúan las promociones? (EC-06)
4. ¿Cómo se detecta la reserva de stock desde varias cuentas? (EC-12)

### Para Legal
1. ¿Cuánto tiempo se pueden conservar la dirección y el teléfono de los pedidos, y quién puede verlos? (OM-12)
