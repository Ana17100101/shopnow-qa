# Criterios de Aceptación y Casos de Prueba: ShopNow

Fuentes: `Lista de HU refinadas.txt` (reglas) y `ShopNow - Contrato API.yaml` v1.6.0 (rutas, campos, códigos y mensajes). Los casos están diseñados, no ejecutados.

## 1. Resumen y Supuestos

**HU analizadas:** HU-01 Catálogo, HU-02A Carrito, HU-02B Importe, HU-03 Pedidos y HU-04 Historial. `AC-xx` es el número del criterio dentro de cada HU de la lista.

### Supuestos aplicados

1. Cada caso parte de los datos de la sección 1.1 recién cargados y con el carrito vacío, salvo que sus precondiciones digan otra cosa.
2. Las solicitudes de carrito y pedidos llevan la credencial válida del cliente A, salvo que el caso indique otra. El catálogo es público.
3. Agregar un producto que ya está en el carrito suma las cantidades, como indica el contrato.
4. Cada `POST` de carrito o pedido usa una `Idempotency-Key` nueva, salvo en los casos de reintento.
5. Los casos de vencimiento necesitan un ambiente donde se pueda adelantar el reloj; el de atomicidad, uno donde se pueda simular un fallo.
6. El estado `CONFIRMADO` se prepara directamente en los datos de prueba, porque la confirmación pertenece al siguiente módulo.
7. `POST /orders` envía `expectedPrices`, el precio unitario que vio el cliente de cada producto del carrito, y `expectedTotal`. En los escenarios Gherkin, `expectedPrices` lleva los precios de la sección 1.1, salvo que se indique otro valor.
8. `POST /orders` también envía `shippingAddress`. D1 y D2 son las direcciones de la sección 1.1; los escenarios Gherkin usan D1, salvo que indiquen otra.
9. Ningún cliente tiene más de un pedido `PENDIENTE` (HU-03 AC-20). Cuando un caso necesita varios pedidos, como máximo uno está `PENDIENTE` y los demás se preparan como `CONFIRMADO` o `CANCELADO`.
10. TC-120 a TC-122, TC-124 y TC-125 necesitan simular el inicio y el resultado de un pago. Si el ambiente no lo permite, se ejecutan con el módulo de pagos.

### Diferencias entre las HU y el contrato

| N.º | Diferencia | Cómo se trató | Quién decide |
|---|---|---|---|
| D-1 | HU-02A AC-06 y HU-04 AC-07 piden HTTP 404 para un carrito o historial ajeno, pero `/cart` y `GET /orders` no reciben un identificador de cliente | **Resuelta:** se valida el acceso cruzado con dos clientes autenticados. Un producto del carrito ajeno (TC-030, TC-091) y un pedido ajeno (TC-065) devuelven 404; las consultas generales devuelven solo los datos propios (TC-029, TC-073) | — |
| D-2 | HU-02B AC-08 y HU-03 AC-02 piden mostrar el importe actualizado, y el error no lo incluía | **Resuelta:** `PRICE_CHANGED` incluye los precios vigentes y el importe actualizado | — |
| D-3 | La HU compara los precios; el contrato comparaba solo el total | **Resuelta:** se compara el precio de cada producto (TC-092). Se mantiene la decisión anterior de avisar también si cambia un descuento (TC-093) | — |
| D-4 | HU-03 no decía qué ocurre con la misma clave y datos distintos | **Resuelta:** se rechaza con HTTP 409 `IDEMPOTENCY_KEY_REUSED` (AC-15, TC-083) | — |
| D-5 | La lista daba el contrato por aprobado, pero el archivo indicaba `BORRADOR` | **Resuelta:** el contrato es definitivo, v1.0.0 | — |
| D-6 | RF-01 incluye el filtro por categoría y el detalle del producto, pero la HU-01 refinada no los mencionaba | **Resuelta:** se añadieron como AC-06 a AC-08 y se prueban en TC-084 a TC-090 | — |
| D-7 | Se cobra envío, pero ni las HU ni el contrato incluían una dirección | **Resuelta:** se guarda en el pedido (AC-16, TC-095 a TC-104). Dirección, distrito y teléfono son obligatorios | — |

### Fuera de esta matriz

- **HU-03 AC-14** (confirmación mediante el pago): corresponde al siguiente módulo.
- **Rendimiento** (p95 ≤ 2 segundos): no es un caso funcional. Se describe en la sección 4.

### 1.1 Datos de prueba

| Cliente | Correo | Uso |
|---|---|---|
| A | ana.perez@dominio.com | Cliente principal |
| B | luis.rojas@dominio.com | Pruebas de acceso y concurrencia |

| ID | Producto | Precio (S/, sin IGV) | Stock | Descuento |
|---|---|---|---|---|
| P01 | Teclado | 100.00 | 10 | 0% |
| P02 | Audífono | 80.00 | 0 | 0% |
| P03 | Mouse | 40.00 | 5 | 10% |
| P04 | Cargador | 50.00 | 3 | 0% |
| P05 | Cable | 19.99 | 10 | 0% |
| P06 | Adaptador | 20.00 | 10 | 0% |
| P07 | Soporte | 20.01 | 10 | 0% |
| P08 | Monitor básico | 199.99 | 10 | 0% |
| P09 | Monitor | 200.00 | 10 | 0% |
| P10 | Monitor plus | 200.01 | 10 | 0% |
| P11 | Silla | 200.00 | 10 | 10% |
| P12 | Funda | 20.00 | 10 | 30% |
| P13 | Mochila | 100.00 | 10 | 29% |
| P14 | Parlante | 100.00 | 10 | 30% |
| P15 | Cámara | 100.00 | 10 | 31% |
| P16 | Lámpara | 20.25 | 10 | 0% |
| P17 | Libreta | 10.05 | 10 | 10% |
| P18 | Agenda | 10.05 | 10 | 10% |
| P19 | Lapicero | 10.14 | 10 | 0% |
| P20 | Marcador | 10.14 | 10 | 0% |
| P21 | Taza | 60.00 | 1 | 0% |
| P22 | Estuche | 33.35 | 10 | 10% |

**Categorías:** `accesorios` (P02 y P03), `monitores` (P08 a P10), `muebles` (P11) y `general` (los demás productos).

| Dirección | addressLine | district | phone |
|---|---|---|---|
| D1 | Av. Larco 123 | Miraflores | 987654321 |
| D2 | Jr. Unión 456 | Lima | 912345678 |

---

## 2. Criterios de Aceptación (BDD / Gherkin)

### HU-01: Consulta del catálogo de productos

```gherkin
# language: es
Característica: Consultar el catálogo de productos

  Escenario: AC-01 y AC-05 - Listado con los datos y el precio vigente
    Dado que el catálogo contiene los productos P01 a P12
    Cuando el cliente consulta GET /products?page=1
    Entonces la respuesta es HTTP 200
    Y cada producto incluye id, name, description, price, category, stock y availability
    Y el precio de P01 es "100.00"

  Esquema del escenario: AC-02 - Paginación de 5 productos
    Dado que el catálogo contiene <total> productos
    Cuando el cliente consulta GET /products?page=<pagina>
    Entonces la respuesta es HTTP 200
    Y se muestran <mostrados> productos y totalPages es <paginas>

    Ejemplos:
      | total | pagina | mostrados | paginas |
      | 5     | 1      | 5         | 1       |
      | 6     | 2      | 1         | 2       |
      | 12    | 3      | 2         | 3       |
      | 12    | 4      | 0         | 3       |

  Esquema del escenario: AC-02 - Página inválida
    Dado que el catálogo contiene 12 productos
    Cuando el cliente consulta GET /products?page=<pagina>
    Entonces la respuesta es HTTP 400 con código "INVALID_PARAMETER"

    Ejemplos:
      | pagina |
      | 0      |
      | abc    |

  Esquema del escenario: AC-03 y AC-04 - Disponibilidad según el stock
    Dado que el producto <producto> tiene stock <stock>
    Cuando el cliente consulta el catálogo
    Entonces el producto <producto> se muestra con disponibilidad "<disponibilidad>"

    Ejemplos:
      | producto | stock | disponibilidad |
      | P02      | 0     | AGOTADO        |
      | P21      | 1     | DISPONIBLE     |

  Esquema del escenario: AC-06 - Filtro por categoría
    Dado que el catálogo contiene los productos P01 a P12
    Cuando el cliente consulta GET /products?category=<categoria>&page=<pagina>
    Entonces la respuesta es HTTP 200
    Y se muestran exactamente los productos "<productos>"
    Y totalItems es <total>

    Ejemplos:
      | categoria  | pagina | productos | total |
      | accesorios | 1      | P02, P03  | 2     |
      | general    | 2      | P12       | 6     |
      | juguetes   | 1      | ninguno   | 0     |

  Esquema del escenario: AC-07 - Detalle del producto y descuento vigente
    Cuando el cliente consulta GET /products/<producto>
    Entonces la respuesta es HTTP 200 con los datos del listado
    Y su descuento vigente es <descuento>

    Ejemplos:
      | producto | descuento |
      | P03      | 10        |
      | P02      | null      |

  Escenario: AC-08 - Producto inexistente
    Dado que no existe el producto P99999999
    Cuando el cliente consulta GET /products/P99999999
    Entonces la respuesta es HTTP 404 con código "PRODUCT_NOT_FOUND"
```

### HU-02A: Gestión del carrito de compras

```gherkin
# language: es
Característica: Gestionar el carrito de compras

  Antecedentes:
    Dado que el cliente A inició sesión y su carrito está vacío

  Esquema del escenario: AC-01, AC-02 y AC-04 - Agregar un producto
    Cuando agrega <cantidad> unidades de <producto>
    Entonces la respuesta es HTTP <http> con código "<codigo>"
    Y la cantidad de <producto> en el carrito es <final>

    Ejemplos:
      | producto | cantidad | http | codigo                | final |
      | P01      | 0        | 422  | INVALID_QUANTITY      | 0     |
      | P01      | 1        | 200  | sin código            | 1     |
      | P01      | 5        | 200  | sin código            | 5     |
      | P01      | 6        | 422  | MAX_QUANTITY_EXCEEDED | 0     |
      | P04      | 3        | 200  | sin código            | 3     |
      | P04      | 4        | 422  | INSUFFICIENT_STOCK    | 0     |
      | P02      | 1        | 422  | INSUFFICIENT_STOCK    | 0     |

  Esquema del escenario: AC-02 y AC-04 - Agregar un producto que ya está en el carrito
    Dado que el carrito contiene 3 unidades de P01
    Cuando agrega <cantidad> unidades de P01
    Entonces la respuesta es HTTP <http>
    Y la cantidad de P01 en el carrito es <final>

    Ejemplos:
      | cantidad | http | final |
      | 2        | 200  | 5     |
      | 3        | 422  | 3     |

  Esquema del escenario: AC-03 y AC-04 - Actualizar la cantidad
    Dado que el carrito contiene 2 unidades de <producto>
    Cuando actualiza la cantidad de <producto> a <cantidad>
    Entonces la respuesta es HTTP <http> con código "<codigo>"
    Y la cantidad de <producto> en el carrito es <final>

    Ejemplos:
      | producto | cantidad | http | codigo                | final |
      | P01      | 0        | 422  | INVALID_QUANTITY      | 2     |
      | P01      | 1        | 200  | sin código            | 1     |
      | P01      | 5        | 200  | sin código            | 5     |
      | P01      | 6        | 422  | MAX_QUANTITY_EXCEEDED | 2     |
      | P04      | 4        | 422  | INSUFFICIENT_STOCK    | 2     |

  Escenario: AC-05 - Eliminar un producto
    Dado que el carrito contiene 2 unidades de P01 y 1 unidad de P03
    Cuando elimina P01
    Entonces la respuesta es HTTP 200
    Y el carrito contiene únicamente 1 unidad de P03

  Escenario: AC-06 - Cada cliente ve únicamente su carrito
    Dado que el carrito de A contiene 2 unidades de P01
    Y el carrito de B contiene 1 unidad de P03
    Cuando B consulta su carrito
    Entonces la respuesta es HTTP 200
    Y el carrito contiene únicamente 1 unidad de P03

  Escenario: AC-07 - El carrito no reserva stock
    Dado que el stock de P01 es 10
    Cuando agrega 5 unidades de P01
    Entonces el stock de P01 sigue siendo 10

  Escenario: AC-08 - El máximo de 5 unidades se aplica a cada pedido
    Dado que el cliente A tiene un pedido "CONFIRMADO" de 5 unidades de P01 y el stock de P01 es 5
    Cuando agrega 5 unidades de P01 al carrito y genera el pedido con expectedTotal 590.00
    Entonces la respuesta es HTTP 201
    Y el stock de P01 es 0
```

### HU-02B: Cálculo del importe del carrito

```gherkin
# language: es
Característica: Calcular el importe del carrito

  Esquema del escenario: AC-01 y AC-03 a AC-07 - Desglose del importe
    Dado que el carrito del cliente A contiene <carrito>
    Cuando consulta GET /cart/summary
    Entonces la respuesta es HTTP 200
    Y el desglose es <subtotal>, <descuento>, <igv>, <envio> y <total>

    Ejemplos: desglose general
      | carrito      | subtotal | descuento | igv   | envio | total  |
      | P01×2, P03×1 | 240.00   | 4.00      | 42.48 | 0.00  | 278.48 |

    Ejemplos: tope de descuento del 30% del subtotal del pedido
      | carrito      | subtotal | descuento | igv   | envio | total  |
      | P13×1        | 100.00   | 29.00     | 12.78 | 12.00 | 95.78  |
      | P14×1        | 100.00   | 30.00     | 12.60 | 12.00 | 94.60  |
      | P15×1        | 100.00   | 30.00     | 12.60 | 12.00 | 94.60  |
      | P01×1, P15×1 | 200.00   | 31.00     | 30.42 | 12.00 | 211.42 |

    Ejemplos: envío según el subtotal menos el descuento
      | carrito | subtotal | descuento | igv   | envio | total  |
      | P08×1   | 199.99   | 0.00      | 36.00 | 12.00 | 247.99 |
      | P09×1   | 200.00   | 0.00      | 36.00 | 0.00  | 236.00 |
      | P10×1   | 200.01   | 0.00      | 36.00 | 0.00  | 236.01 |
      | P11×1   | 200.00   | 20.00     | 32.40 | 12.00 | 224.40 |

    Ejemplos: redondeo
      | carrito      | subtotal | descuento | igv  | envio | total |
      | P16×1        | 20.25    | 0.00      | 3.65 | 12.00 | 35.90 |
      | P22×1        | 33.35    | 3.34      | 5.40 | 12.00 | 47.41 |
      | P17×1, P18×1 | 20.10    | 2.01      | 3.26 | 12.00 | 33.35 |
      | P19×1, P20×1 | 20.28    | 0.00      | 3.65 | 12.00 | 35.93 |

  Escenario: AC-09 - El envío se evalúa con el descuento ya redondeado
    Dado que P01 cuesta 100.04 con 10% de descuento y P08 cuesta 109.96 sin descuento
    Y el carrito contiene 1 unidad de P01 y 1 de P08
    Cuando consulta GET /cart/summary
    Entonces el descuento es 10.00 y el envío es 0.00
    Y el total es 236.00

  Escenario: AC-10 - El redondeo supera el tope del 30% por menos de un céntimo
    Dado que P22 cuesta 33.35 con 31% de descuento
    Y el carrito contiene 1 unidad de P22
    Cuando consulta GET /cart/summary
    Entonces el descuento es 10.01 y el total es 39.54

  Esquema del escenario: AC-02 - Importe mínimo antes del descuento, IGV y envío
    Dado que el carrito del cliente A contiene <carrito>
    Cuando genera el pedido con expectedTotal <total>
    Entonces la respuesta es HTTP <http>
    Y el resultado es "<resultado>"

    Ejemplos:
      | carrito | total | http | resultado           |
      | P05×1   | 35.59 | 422  | MINIMUM_NOT_REACHED |
      | P06×1   | 35.60 | 201  | PENDIENTE           |
      | P07×1   | 35.61 | 201  | PENDIENTE           |
      | P12×1   | 28.52 | 201  | PENDIENTE           |

  Esquema del escenario: AC-08 - El precio cambia antes de generar el pedido
    Dado que el carrito contiene 1 unidad de P01 y el cliente vio un total de 130.00
    Y el precio de P01 cambió de 100.00 a <precio>
    Cuando genera el pedido con expectedTotal 130.00
    Entonces la respuesta es HTTP 409 con código "PRICE_CHANGED"
    Y no se crea el pedido
    Y el carrito conserva 1 unidad de P01
    Y la respuesta incluye el precio vigente de P01, <precio>, y el total actualizado, <nuevo_total>

    Ejemplos:
      | precio | nuevo_total |
      | 120.00 | 153.60      |
      | 80.00  | 106.40      |
```

### HU-03: Generación y consulta de pedidos

```gherkin
# language: es
Característica: Generar y consultar pedidos

  Antecedentes:
    Dado que el cliente A inició sesión

  Escenario: AC-01 - Carrito vacío
    Dado que el carrito está vacío
    Cuando genera el pedido con expectedTotal 0.00
    Entonces la respuesta es HTTP 422 con código "EMPTY_CART"
    Y no se crea ningún pedido

  Escenario: AC-01 - Subtotal menor que el mínimo
    Dado que el carrito contiene 1 unidad de P05
    Cuando genera el pedido con expectedTotal 35.59
    Entonces la respuesta es HTTP 422 con código "MINIMUM_NOT_REACHED"
    Y no se crea ningún pedido

  Escenario: AC-02 - Confirmar el importe actualizado
    Dado que el pedido fue rechazado con "PRICE_CHANGED" y el nuevo total es 153.60
    Cuando genera el pedido con el precio 120.00 para P01 y expectedTotal 153.60
    Entonces la respuesta es HTTP 201
    Y el total del pedido es "153.60"

  Escenario: AC-02 - Los precios cambian, pero el total es el mismo
    Dado que el carrito contiene 1 unidad de P01 y 1 de P09, con un total de 354.00
    Y el precio de P01 subió de 100.00 a 110.00 y el de P09 bajó de 200.00 a 190.00
    Cuando genera el pedido con los precios anteriores y expectedTotal 354.00
    Entonces la respuesta es HTTP 409 con código "PRICE_CHANGED"
    Y la respuesta incluye P01 a 110.00, P09 a 190.00 y un total de 354.00
    Y no se crea ningún pedido

  Escenario: AC-02 - Cambia el descuento, pero no el precio
    Dado que el carrito contiene 1 unidad de P03, con un total de 54.48
    Y el descuento de P03 bajó de 10% a 0%
    Cuando genera el pedido con el precio 40.00 para P03 y expectedTotal 54.48
    Entonces la respuesta es HTTP 409 con código "PRICE_CHANGED"
    Y la respuesta incluye P03 a 40.00 y un total de 59.20
    Y no se crea ningún pedido

  Escenario: AC-03 - Stock insuficiente en uno de los productos
    Dado que el carrito contiene 1 unidad de P01 y 3 de P04
    Y el stock de P04 bajó de 3 a 2
    Cuando genera el pedido con expectedTotal 295.00
    Entonces la respuesta es HTTP 409 con código "INSUFFICIENT_STOCK"
    Y no se crea el pedido
    Y el stock de P01 es 10 y el de P04 es 2

  Escenario: AC-04 y AC-08 - Pedido creado correctamente
    Dado que el carrito contiene 2 unidades de P01 y 1 de P03
    Cuando genera el pedido con expectedTotal 278.48
    Entonces la respuesta es HTTP 201
    Y el pedido tiene un identificador, sus productos, cantidades, importes y estado "PENDIENTE"
    Y el stock de P01 es 8 y el de P03 es 4
    Y el carrito está vacío

  Escenario: AC-05 y AC-06 - Reintento con la misma clave
    Dado que el cliente creó el pedido O1 con la clave "K-001" y expectedTotal 130.00
    Cuando repite la solicitud con la clave "K-001" y los mismos datos
    Entonces la respuesta es HTTP 200 con el pedido O1
    Y existe exactamente 1 pedido

  Escenario: AC-15 - Misma clave con datos distintos
    Dado que el cliente creó el pedido O1 con la clave "K-003" y expectedTotal 130.00
    Y después agregó 2 unidades de P01 al carrito
    Cuando genera otro pedido con la clave "K-003" y expectedTotal 236.00
    Entonces la respuesta es HTTP 409 con código "IDEMPOTENCY_KEY_REUSED"
    Y existe únicamente el pedido O1
    Y el stock de P01 es 9 y el carrito conserva 2 unidades

  Escenario: AC-05 - Dos solicitudes simultáneas con la misma clave
    Dado que el carrito contiene 1 unidad de P01 con stock 10
    Cuando se envían 2 solicitudes simultáneas con la clave "K-002" y expectedTotal 130.00
    Entonces ambas respuestas contienen el mismo identificador de pedido
    Y existe exactamente 1 pedido y el stock de P01 es 9

  Escenario: AC-17 - Reutilizar la clave después de un cambio de precio
    Dado que el pedido con la clave "K-005" fue rechazado con "PRICE_CHANGED" y el nuevo total es 153.60
    Cuando genera el pedido con la clave "K-005", el precio 120.00 para P01 y expectedTotal 153.60
    Entonces la respuesta es HTTP 201
    Y existe exactamente 1 pedido

  Escenario: AC-17 - Reutilizar la clave después de un error interno
    Dado que el carrito contiene 2 unidades de P01 con stock 10
    Y el pedido con la clave "K-006" falló con "INTERNAL_ERROR"
    Cuando repite la solicitud con la clave "K-006" y los mismos datos
    Entonces la respuesta es HTTP 201
    Y existe exactamente 1 pedido y el stock de P01 es 8

  Escenario: AC-18 - Dos clientes usan la misma clave
    Dado que el cliente A creó un pedido con la clave "K-007"
    Cuando el cliente B genera su pedido con la clave "K-007"
    Entonces la respuesta es HTTP 201 con un pedido distinto, que pertenece a B

  Escenario: AC-18 - La misma clave en el carrito y en el pedido
    Dado que el cliente agregó 1 unidad de P01 al carrito con la clave "K-008"
    Cuando genera el pedido con la clave "K-008" y expectedTotal 130.00
    Entonces la respuesta es HTTP 201

  Escenario: AC-19 - Cambia el precio y también falta stock
    Dado que el carrito contiene 3 unidades de P04, con un total de 189.00
    Y el precio de P04 subió de 50.00 a 60.00 y su stock bajó de 3 a 2
    Cuando genera el pedido con el precio 50.00 para P04 y expectedTotal 189.00
    Entonces la respuesta es HTTP 409 con código "PRICE_CHANGED"
    Y no se crea ningún pedido

  Escenario: AC-20 - Rechazar otro pedido mientras hay uno pendiente
    Dado que el cliente A tiene el pedido O1 en estado "PENDIENTE"
    Y su carrito contiene 1 unidad de P06 con stock 10
    Cuando genera el pedido con expectedTotal 35.60 y una clave nueva
    Entonces la respuesta es HTTP 409 con código "PENDING_ORDER_EXISTS" y el identificador de O1
    Y existe únicamente el pedido O1
    Y el stock de P06 es 10 y el carrito conserva 1 unidad

  Esquema del escenario: AC-20 - Permitir otro pedido cuando el anterior ya no está pendiente
    Dado que el cliente A tiene el pedido O1 en estado "<estado>"
    Y su carrito contiene 1 unidad de P06
    Cuando genera el pedido con expectedTotal 35.60
    Entonces la respuesta es HTTP 201

    Ejemplos:
      | estado     |
      | CANCELADO  |
      | CONFIRMADO |

  Escenario: AC-20 - Dos solicitudes simultáneas con claves distintas
    Dado que el carrito contiene 1 unidad de P01 con stock 10 y el cliente A no tiene pedidos
    Cuando se envían 2 solicitudes simultáneas con las claves "K-009" y "K-010" y expectedTotal 130.00
    Entonces una respuesta es HTTP 201 y la otra es HTTP 409 con código "PENDING_ORDER_EXISTS"
    Y existe exactamente 1 pedido y el stock de P01 es 9

  Escenario: AC-07 - Fallo durante la creación
    Dado que el carrito contiene 2 unidades de P01 con stock 10
    Y la base de datos falla después de reservar el stock
    Cuando genera el pedido con expectedTotal 236.00
    Entonces la respuesta es HTTP 500 con código "INTERNAL_ERROR"
    Y no existe ningún pedido, el stock de P01 es 10 y el carrito conserva 2 unidades

  Escenario: AC-09 - Consultar un pedido propio
    Dado que el cliente A tiene el pedido O1 en estado "PENDIENTE"
    Cuando consulta GET /orders/{id de O1}
    Entonces la respuesta es HTTP 200 con el detalle y el estado "PENDIENTE"

  Esquema del escenario: AC-10 - Pedido ajeno o inexistente
    Dado que el pedido O2 pertenece al cliente B
    Cuando el cliente A consulta el pedido <pedido>
    Entonces la respuesta es HTTP 404 con código "ORDER_NOT_FOUND"

    Ejemplos:
      | pedido                               |
      | O2                                   |
      | 00000000-0000-4000-8000-000000000000 |

  Esquema del escenario: AC-12 - Vencimiento de un pedido pendiente
    Dado que un pedido de 2 unidades de P01 está "PENDIENTE" y el stock de P01 es 8
    Cuando transcurren <tiempo> desde su creación sin confirmarse
    Entonces el estado es "<estado>" y el stock de P01 es <stock>

    Ejemplos:
      | tiempo      | estado    | stock |
      | 29 min 59 s | PENDIENTE | 8     |
      | 30 min 0 s  | CANCELADO | 10    |
      | 30 min 1 s  | CANCELADO | 10    |

  Escenario: AC-22 - Esperar un pago iniciado a tiempo
    Dado que un pedido de 2 unidades de P01 está "PENDIENTE" y el stock de P01 es 8
    Y su pago se inició a los 29 min 59 s y aún no tiene resultado
    Cuando transcurren 30 min 1 s desde la creación del pedido
    Entonces el estado es "PENDIENTE" y el stock de P01 es 8

  Esquema del escenario: AC-22 - Resultado del pago después de los 30 minutos
    Dado que un pedido de 2 unidades de P01 sigue "PENDIENTE" por un pago iniciado a tiempo
    Cuando el pago termina como "<pago>" a los 31 minutos de la creación del pedido
    Entonces el estado es "<estado>" y el stock de P01 es <stock>

    Ejemplos:
      | pago      | estado     | stock |
      | aprobado  | CONFIRMADO | 8     |
      | rechazado | CANCELADO  | 10    |

  Esquema del escenario: AC-22 - Plazo máximo para esperar el pago
    Dado que un pedido de 2 unidades de P01 está "PENDIENTE" y el stock de P01 es 8
    Y su pago se inició a los 29 min 59 s y no tiene resultado
    Cuando transcurren <tiempo> desde el inicio del pago
    Entonces el estado es "<estado>" y el stock de P01 es <stock>

    Ejemplos:
      | tiempo      | estado    | stock |
      | 29 min 59 s | PENDIENTE | 8     |
      | 30 min 0 s  | CANCELADO | 10    |

  Escenario: AC-11 - Un pedido confirmado no se cancela
    Dado que un pedido de 2 unidades de P01 está "CONFIRMADO" y el stock de P01 es 8
    Cuando transcurren 30 min 1 s desde su creación
    Entonces el estado es "CONFIRMADO" y el stock de P01 es 8

  Escenario: AC-16 - Guardar la dirección de envío
    Dado que el carrito contiene 1 unidad de P01
    Cuando genera el pedido con expectedTotal 130.00 y la dirección "Av. Larco 123", "Miraflores", "987654321"
    Entonces la respuesta es HTTP 201
    Y GET /orders/{id del pedido} muestra la misma dirección, distrito y teléfono

  Esquema del escenario: AC-16 - Dirección de envío inválida
    Dado que el carrito contiene 1 unidad de P01
    Cuando genera el pedido con la dirección "<direccion>", el distrito "<distrito>" y el teléfono "<telefono>"
    Entonces la respuesta es HTTP 400 con código "INVALID_PARAMETER"
    Y no se crea ningún pedido y el stock de P01 es 10

    Ejemplos:
      | direccion     | distrito   | telefono   |
      |               | Miraflores | 987654321  |
      | Av. Larco 123 |            | 987654321  |
      | Av. Larco 123 | Miraflores | 98765432   |
      | Av. Larco 123 | Miraflores | 9876543210 |
      | Av. Larco 123 | Miraflores | 887654321  |

  Esquema del escenario: AC-21 - Distrito fuera de la zona de envío
    Dado que el carrito contiene 1 unidad de P01
    Cuando genera el pedido con la dirección "Av. Larco 123", el distrito "<distrito>" y el teléfono "987654321"
    Entonces la respuesta es HTTP 400 con código "INVALID_PARAMETER"
    Y no se crea ningún pedido y el stock de P01 es 10

    Ejemplos:
      | distrito |
      | Cayma    |
      | Huaral   |

  Esquema del escenario: AC-21 - Distrito de Lima Metropolitana o del Callao
    Dado que el carrito contiene 1 unidad de P01
    Cuando genera el pedido con expectedTotal 130.00 y el distrito "<distrito>"
    Entonces la respuesta es HTTP 201
    Y el pedido guarda el distrito "<distrito>"

    Ejemplos:
      | distrito    |
      | Jesús María |
      | Callao      |

  Escenario: AC-13 - La cancelación no restaura el carrito
    Dado que un pedido de 2 unidades de P01 está "PENDIENTE" y el carrito está vacío
    Cuando el pedido se cancela por vencimiento
    Entonces el stock de P01 vuelve a 10
    Y el carrito sigue vacío
```

### HU-04: Consulta del historial de pedidos

```gherkin
# language: es
Característica: Consultar el historial de pedidos

  Escenario: AC-01 a AC-04 y AC-07 - Historial propio, completo y ordenado
    Dado que A tiene O1 "CANCELADO" del 2026-12-01, O2 "CONFIRMADO" del 2026-12-05 y O3 "PENDIENTE" del 2026-12-10
    Y B tiene el pedido O4
    Cuando A consulta GET /orders
    Entonces la respuesta es HTTP 200
    Y la lista contiene exactamente O3, O2 y O1, en ese orden
    Y cada pedido incluye identificador, fecha de creación, importe total y estado

  Esquema del escenario: AC-05 - Paginación de 5 pedidos
    Dado que A tiene <total> pedidos
    Cuando consulta GET /orders?page=<pagina>
    Entonces la respuesta es HTTP 200
    Y se muestran <mostrados> pedidos y totalPages es <paginas>

    Ejemplos:
      | total | pagina | mostrados | paginas |
      | 5     | 1      | 5         | 1       |
      | 6     | 2      | 1         | 2       |
      | 6     | 3      | 0         | 2       |

  Escenario: AC-05 - Página menor que 1
    Dado que A tiene 6 pedidos
    Cuando consulta GET /orders?page=0
    Entonces la respuesta es HTTP 400 con código "INVALID_PARAMETER"

  Escenario: AC-06 - Cliente sin pedidos
    Dado que A no tiene pedidos
    Cuando consulta GET /orders
    Entonces la respuesta es HTTP 200 con una lista vacía
```

---

## 3. Matriz de Casos de Prueba Funcionales

### HU-01: Catálogo

| ID | Trazabilidad | Título | Tipo | Técnica | Precondiciones | Pasos | Datos de Entrada | Resultado Esperado |
|---|---|---|---|---|---|---|---|---|
| TC-001 | HU-01 / AC-01 | Verificar los campos del listado | Positivo | EP | Catálogo: solo P01 a P12 | 1. Enviar GET /products. 2. Revisar los campos de cada producto | page=1 | HTTP 200; `items` contiene P01 a P05; cada uno tiene id, name, description, price, category, stock y availability; P01 muestra name "Teclado" |
| TC-002 | HU-01 / AC-02 | Mostrar una sola página con 5 productos | Límite | BVA | Catálogo: solo P01 a P05 | 1. Enviar GET /products | page=1 | HTTP 200; 5 productos; totalItems 5; totalPages 1 |
| TC-003 | HU-01 / AC-02 | Pasar a una segunda página con 6 productos | Límite | BVA | Catálogo: solo P01 a P06 | 1. Enviar GET /products con page=1. 2. Enviar GET /products con page=2 | page=1 y page=2 | Ambas HTTP 200; la página 1 muestra P01 a P05 y la 2 solo P06; totalPages 2 |
| TC-004 | HU-01 / AC-02 | Recorrer todas las páginas sin repetir ni omitir productos | Positivo | Flujo E2E | Catálogo: solo P01 a P12 | 1. Consultar la página 1. 2. Consultar la página 2. 3. Consultar la página 3 | page=1, page=2 y page=3 | HTTP 200 en las tres; 5, 5 y 2 productos; los 12 aparecen una sola vez |
| TC-005 | HU-01 / AC-02 | Consultar una página posterior a la última | Límite | BVA | Catálogo: solo P01 a P12 | 1. Enviar GET /products | page=4 | HTTP 200; `items` es []; totalPages 3 |
| TC-006 | HU-01 / AC-02 | Rechazar la página 0 | Límite | BVA | Catálogo: solo P01 a P12 | 1. Enviar GET /products | page=0 | HTTP 400; code INVALID_PARAMETER |
| TC-007 | HU-01 / AC-02 | Rechazar una página no numérica | Negativo | EP | Catálogo: solo P01 a P12 | 1. Enviar GET /products | page=abc | HTTP 400; code INVALID_PARAMETER |
| TC-008 | HU-01 / AC-03 | Mostrar como agotado un producto sin stock | Límite | BVA | Catálogo: solo P01 a P12; P02 con stock 0 | 1. Enviar GET /products. 2. Buscar P02 en la lista | page=1 | HTTP 200; P02 está en la lista con stock 0 y availability AGOTADO |
| TC-009 | HU-01 / AC-04 | Mostrar como disponible un producto con 1 unidad | Límite | BVA | Catálogo: solo P21, con stock 1 | 1. Enviar GET /products | page=1 | HTTP 200; P21 tiene stock 1 y availability DISPONIBLE |
| TC-010 | HU-01 / AC-05 | Mostrar el precio vigente después de un cambio | Positivo | EP | Catálogo: solo P01 a P12; el precio de P01 cambió de 100.00 a 120.00 | 1. Enviar GET /products. 2. Revisar el precio de P01 | page=1 | HTTP 200; el price de P01 es "120.00" |
| TC-084 | HU-01 / AC-06 | Filtrar los productos de una categoría | Positivo | EP | Catálogo: solo P01 a P12 | 1. Enviar GET /products | category=accesorios, page=1 | HTTP 200; `items` contiene exactamente P02 y P03; P02 aparece como AGOTADO; totalItems 2 |
| TC-085 | HU-01 / AC-06 | Filtrar por una categoría sin productos | Negativo | EP | Catálogo: solo P01 a P12; ninguno es de la categoría juguetes | 1. Enviar GET /products | category=juguetes, page=1 | HTTP 200; `items` es []; totalItems 0; totalPages 0 |
| TC-086 | HU-01 / AC-02; HU-01 / AC-06 | Paginar los resultados de un filtro | Límite | BVA | Catálogo: solo P01 a P12; 6 son de la categoría general | 1. Enviar GET /products con page=1. 2. Enviar GET /products con page=2 | category=general, page=1 y page=2 | HTTP 200 en ambas; la página 1 muestra P01, P04, P05, P06 y P07, y la 2 solo P12; totalItems 6; totalPages 2 |
| TC-087 | HU-01 / AC-07 | Consultar el detalle de un producto con descuento | Positivo | EP | P03 a S/ 40.00, stock 5 y descuento de 10% | 1. Enviar GET /products/P03 | productId=P03 | HTTP 200; id P03, name "Mouse", price "40.00", stock 5, availability DISPONIBLE y category accesorios; tiene description; currentDiscount.percentage 10 |
| TC-088 | HU-01 / AC-07 | Consultar el detalle de un producto agotado y sin descuento | Positivo | EP | P02 a S/ 80.00, stock 0 y sin descuento | 1. Enviar GET /products/P02 | productId=P02 | HTTP 200; id P02, price "80.00", stock 0 y availability AGOTADO; currentDiscount es null |
| TC-089 | HU-01 / AC-08 | Consultar un producto inexistente | Negativo | EP | P99999999 no existe | 1. Enviar GET /products/P99999999 | productId=P99999999 | HTTP 404; code PRODUCT_NOT_FOUND; mensaje "El producto no fue encontrado." |
| TC-090 | HU-01 / AC-08 | Rechazar un identificador con formato inválido | Negativo | EP | Datos de la sección 1.1 | 1. Enviar GET /products/ABC | productId=ABC | HTTP 400; code INVALID_PARAMETER |

### HU-02A: Carrito

| ID | Trazabilidad | Título | Tipo | Técnica | Precondiciones | Pasos | Datos de Entrada | Resultado Esperado |
|---|---|---|---|---|---|---|---|---|
| TC-011 | HU-02A / AC-01; HU-02A / AC-02 | Agregar la cantidad mínima | Límite | BVA | Carrito vacío; P01 con stock 10 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=1 | HTTP 200; el carrito contiene P01 con quantity 1 y unitPrice "100.00" |
| TC-012 | HU-02A / AC-02 | Agregar la cantidad máxima | Límite | BVA | Carrito vacío; P01 con stock 10 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=5 | HTTP 200; el carrito contiene P01 con quantity 5 |
| TC-013 | HU-02A / AC-04 | Rechazar agregar 0 unidades | Límite | BVA | Carrito vacío | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=0 | HTTP 422; code INVALID_QUANTITY; mensaje "La cantidad debe ser mayor que cero."; el carrito sigue vacío |
| TC-014 | HU-02A / AC-04 | Rechazar agregar 6 unidades | Límite | BVA | Carrito vacío; P01 con stock 10 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=6 | HTTP 422; code MAX_QUANTITY_EXCEEDED; mensaje "Puedes comprar hasta 5 unidades del mismo producto."; el carrito sigue vacío |
| TC-015 | HU-02A / AC-02 | Agregar una cantidad igual al stock | Límite | BVA | Carrito vacío; P04 con stock 3 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P04, quantity=3 | HTTP 200; el carrito contiene P04 con quantity 3 |
| TC-016 | HU-02A / AC-04 | Rechazar una cantidad superior al stock | Límite | BVA | Carrito vacío; P04 con stock 3 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P04, quantity=4 | HTTP 422; code INSUFFICIENT_STOCK; mensaje "No hay stock suficiente."; el carrito sigue vacío |
| TC-017 | HU-02A / AC-04 | Rechazar un producto agotado | Negativo | EP | Carrito vacío; P02 con stock 0 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P02, quantity=1 | HTTP 422; code INSUFFICIENT_STOCK; el carrito sigue vacío |
| TC-018 | HU-02A / AC-02 | Sumar unidades hasta llegar a 5 | Límite | BVA | El carrito contiene 3 unidades de P01 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=2 | HTTP 200; una sola línea de P01 con quantity 5 |
| TC-019 | HU-02A / AC-04 | Rechazar una suma que supera 5 unidades | Límite | BVA | El carrito contiene 3 unidades de P01 | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=3 | HTTP 422; code MAX_QUANTITY_EXCEEDED; P01 conserva quantity 3 |
| TC-020 | HU-02A / AC-04 | Rechazar un producto inexistente | Negativo | EP | Carrito vacío; P99999999 no existe | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P99999999, quantity=1 | HTTP 404; code PRODUCT_NOT_FOUND; el carrito sigue vacío |
| TC-021 | HU-02A / AC-04 | Rechazar una cantidad decimal | Negativo | EP | Carrito vacío | 1. Enviar POST /cart/items. 2. Consultar GET /cart | productId=P01, quantity=1.5 | HTTP 400; code INVALID_PARAMETER; el carrito sigue vacío |
| TC-022 | HU-02A / AC-03 | Actualizar a la cantidad mínima | Límite | BVA | El carrito contiene 2 unidades de P01 | 1. Enviar PATCH /cart/items/P01. 2. Consultar GET /cart | quantity=1 | HTTP 200; P01 queda con quantity 1 |
| TC-023 | HU-02A / AC-03 | Actualizar a la cantidad máxima | Límite | BVA | El carrito contiene 2 unidades de P01 | 1. Enviar PATCH /cart/items/P01. 2. Consultar GET /cart | quantity=5 | HTTP 200; P01 queda con quantity 5, no 7 |
| TC-024 | HU-02A / AC-03; HU-02A / AC-04 | Rechazar una actualización a 0 | Límite | BVA | El carrito contiene 2 unidades de P01 | 1. Enviar PATCH /cart/items/P01. 2. Consultar GET /cart | quantity=0 | HTTP 422; code INVALID_QUANTITY; P01 conserva quantity 2 |
| TC-025 | HU-02A / AC-03; HU-02A / AC-04 | Rechazar una actualización a 6 | Límite | BVA | El carrito contiene 2 unidades de P01 | 1. Enviar PATCH /cart/items/P01. 2. Consultar GET /cart | quantity=6 | HTTP 422; code MAX_QUANTITY_EXCEEDED; P01 conserva quantity 2 |
| TC-026 | HU-02A / AC-03; HU-02A / AC-04 | Rechazar una actualización superior al stock | Límite | BVA | El carrito contiene 2 unidades de P04, con stock 3 | 1. Enviar PATCH /cart/items/P04. 2. Consultar GET /cart | quantity=4 | HTTP 422; code INSUFFICIENT_STOCK; P04 conserva quantity 2 |
| TC-027 | HU-02A / AC-05 | Eliminar un producto del carrito | Positivo | EP | El carrito contiene 2 unidades de P01 y 1 de P03 | 1. Enviar DELETE /cart/items/P01. 2. Consultar GET /cart | productId=P01 | HTTP 200; el carrito contiene solo P03 con quantity 1 |
| TC-028 | HU-02A / AC-05 | Rechazar la eliminación de un producto que no está en el carrito | Negativo | EP | El carrito contiene 1 unidad de P03 | 1. Enviar DELETE /cart/items/P01. 2. Consultar GET /cart | productId=P01 | HTTP 404; code CART_ITEM_NOT_FOUND; P03 conserva quantity 1 |
| TC-029 | HU-02A / AC-06 | Consultar solo el carrito propio | Positivo | EP | Carrito de A: 2 unidades de P01. Carrito de B: 1 unidad de P03 | 1. Enviar GET /cart con la credencial de B | Cliente luis.rojas@dominio.com | HTTP 200; contiene solo P03 con quantity 1; no aparece P01 |
| TC-030 | HU-02A / AC-06 | Impedir que un cliente modifique el carrito de otro | Negativo | EP | Carrito de A: 2 unidades de P01. Carrito de B: 1 unidad de P03 | 1. Enviar DELETE /cart/items/P01 con la credencial de B. 2. Consultar GET /cart con la credencial de A | productId=P01, cliente luis.rojas@dominio.com | HTTP 404; code CART_ITEM_NOT_FOUND; el carrito de A conserva P01 con quantity 2 |
| TC-031 | HU-02A / AC-06 | Rechazar la consulta sin credencial | Negativo | EP | Carrito de A: 2 unidades de P01 | 1. Enviar GET /cart sin la cabecera Authorization | Authorization: ausente | HTTP 401; code UNAUTHORIZED; la respuesta no contiene `items` |
| TC-032 | HU-02A / AC-07 | Comprobar que el carrito no reserva stock | Positivo | Flujo E2E | Carrito vacío; P01 con stock 10 | 1. Agregar P01. 2. Consultar GET /products/P01. 3. Eliminar P01 del carrito. 4. Consultar GET /products/P01 | productId=P01, quantity=5 | El stock de P01 es 10 en los pasos 2 y 4 |
| TC-091 | HU-02A / AC-06 | Impedir que un cliente cambie la cantidad en el carrito de otro | Negativo | EP | Carrito de A: 2 unidades de P01. Carrito de B: 1 unidad de P03 | 1. Enviar PATCH /cart/items/P01 con la credencial de B. 2. Consultar GET /cart con la credencial de A | productId=P01, quantity=5, cliente luis.rojas@dominio.com | HTTP 404; code CART_ITEM_NOT_FOUND; el carrito de A conserva P01 con quantity 2 |
| TC-116 | HU-02A / AC-08 | Comprar 5 unidades de un producto ya comprado en otro pedido | Límite | BVA | A tiene un pedido CONFIRMADO de 5 unidades de P01, preparado en los datos; P01 con stock 5; carrito vacío | 1. Enviar POST /cart/items. 2. Enviar POST /orders. 3. Consultar GET /products/P01 | Paso 1: productId=P01, quantity=5. Paso 2: expectedTotal=590.00; expectedPrices=P01:100.00; shippingAddress=D1 | Paso 1: HTTP 200. Paso 2: HTTP 201; P01 con quantity 5; total 590.00. Paso 3: stock 0 |

### HU-02B: Importe

| ID | Trazabilidad | Título | Tipo | Técnica | Precondiciones | Pasos | Datos de Entrada | Resultado Esperado |
|---|---|---|---|---|---|---|---|---|
| TC-033 | HU-02B / AC-01; HU-02B / AC-06 | Calcular el desglose con varios productos | Positivo | Flujo E2E | Carrito: P01×2, P03×1 | 1. Enviar GET /cart/summary | P01 a S/ 100.00; P03 a S/ 40.00 con 10% | HTTP 200; subtotal 240.00; discount 4.00; igv 42.48; shipping 0.00; total 278.48 |
| TC-034 | HU-02B / AC-06 | Calcular el importe de un carrito vacío | Límite | BVA | Carrito vacío | 1. Enviar GET /cart/summary | 0 productos | HTTP 200; los cinco importes son "0.00", incluido el envío |
| TC-035 | HU-02B / AC-03 | Aplicar un descuento menor que el tope | Límite | BVA | Carrito: P13×1 | 1. Enviar GET /cart/summary | P13 a S/ 100.00 con 29% | HTTP 200; subtotal 100.00; discount 29.00; igv 12.78; shipping 12.00; total 95.78 |
| TC-036 | HU-02B / AC-03 | Aplicar un descuento igual al tope | Límite | BVA | Carrito: P14×1 | 1. Enviar GET /cart/summary | P14 a S/ 100.00 con 30% | HTTP 200; subtotal 100.00; discount 30.00; igv 12.60; shipping 12.00; total 94.60 |
| TC-037 | HU-02B / AC-03 | Limitar al 30% un descuento mayor | Límite | BVA | Carrito: P15×1 | 1. Enviar GET /cart/summary | P15 a S/ 100.00 con 31% | HTTP 200; subtotal 100.00; discount 30.00; igv 12.60; shipping 12.00; total 94.60 |
| TC-038 | HU-02B / AC-03 | Evaluar el tope sobre el subtotal del pedido y no del producto | Positivo | Tabla de Decisión | Carrito: P01×1, P15×1 | 1. Enviar GET /cart/summary | P01 a S/ 100.00 sin descuento; P15 a S/ 100.00 con 31% | HTTP 200; subtotal 200.00; discount 31.00; igv 30.42; shipping 12.00; total 211.42 |
| TC-039 | HU-02B / AC-04 | Cobrar envío con un neto de S/ 199.99 | Límite | BVA | Carrito: P08×1 | 1. Enviar GET /cart/summary | P08 a S/ 199.99 | HTTP 200; subtotal 199.99; discount 0.00; igv 36.00; shipping 12.00; total 247.99 |
| TC-040 | HU-02B / AC-04 | Dar envío gratuito con un neto de S/ 200.00 | Límite | BVA | Carrito: P09×1 | 1. Enviar GET /cart/summary | P09 a S/ 200.00 | HTTP 200; subtotal 200.00; discount 0.00; igv 36.00; shipping 0.00; total 236.00 |
| TC-041 | HU-02B / AC-04 | Dar envío gratuito con un neto de S/ 200.01 | Límite | BVA | Carrito: P10×1 | 1. Enviar GET /cart/summary | P10 a S/ 200.01 | HTTP 200; subtotal 200.01; discount 0.00; igv 36.00; shipping 0.00; total 236.01 |
| TC-042 | HU-02B / AC-04 | Cobrar envío si el descuento baja el neto de S/ 200.00 | Positivo | Tabla de Decisión | Carrito: P11×1 | 1. Enviar GET /cart/summary | P11 a S/ 200.00 con 10% | HTTP 200; subtotal 200.00; discount 20.00; igv 32.40; shipping 12.00; total 224.40 |
| TC-043 | HU-02B / AC-05; HU-02B / AC-07 | Redondear hacia arriba el medio céntimo del IGV | Límite | BVA | Carrito: P16×1 | 1. Enviar GET /cart/summary | P16 a S/ 20.25; IGV sin redondear 3.645 | HTTP 200; subtotal 20.25; discount 0.00; igv 3.65; shipping 12.00; total 35.90 |
| TC-044 | HU-02B / AC-07 | Redondear hacia arriba el medio céntimo del descuento | Límite | BVA | Carrito: P22×1 | 1. Enviar GET /cart/summary | P22 a S/ 33.35 con 10%; descuento sin redondear 3.335 | HTTP 200; subtotal 33.35; discount 3.34; igv 5.40; shipping 12.00; total 47.41 |
| TC-045 | HU-02B / AC-07 | Redondear el descuento total una sola vez | Positivo | EP | Carrito: P17×1, P18×1 | 1. Enviar GET /cart/summary | P17 y P18 a S/ 10.05 con 10% | HTTP 200; subtotal 20.10; discount 2.01; igv 3.26; shipping 12.00; total 33.35; el descuento no es 2.02 |
| TC-046 | HU-02B / AC-07 | Redondear el IGV total una sola vez | Positivo | EP | Carrito: P19×1, P20×1 | 1. Enviar GET /cart/summary | P19 y P20 a S/ 10.14 | HTTP 200; subtotal 20.28; discount 0.00; igv 3.65; shipping 12.00; total 35.93; el IGV no es 3.66 |
| TC-047 | HU-02B / AC-02; HU-03 / AC-01 | Rechazar un subtotal de S/ 19.99 | Límite | BVA | Carrito: P05×1 | 1. Enviar POST /orders. 2. Consultar GET /orders | expectedTotal=35.59; expectedPrices=P05:19.99; shippingAddress=D1 | HTTP 422; code MINIMUM_NOT_REACHED; mensaje "El importe mínimo de compra es S/ 20.00."; no se crea el pedido |
| TC-048 | HU-02B / AC-02; HU-03 / AC-01 | Aceptar un subtotal de S/ 20.00 | Límite | BVA | Carrito: P06×1 | 1. Enviar POST /orders | expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1 | HTTP 201; status PENDIENTE; subtotal 20.00; discount 0.00; igv 3.60; shipping 12.00; total 35.60 |
| TC-049 | HU-02B / AC-02; HU-03 / AC-01 | Aceptar un subtotal de S/ 20.01 | Límite | BVA | Carrito: P07×1 | 1. Enviar POST /orders | expectedTotal=35.61; expectedPrices=P07:20.01; shippingAddress=D1 | HTTP 201; status PENDIENTE; subtotal 20.01; discount 0.00; igv 3.60; shipping 12.00; total 35.61 |
| TC-050 | HU-02B / AC-02 | Evaluar el mínimo antes del descuento | Positivo | Tabla de Decisión | Carrito: P12×1 | 1. Enviar POST /orders | expectedTotal=28.52; expectedPrices=P12:20.00; shippingAddress=D1 | HTTP 201; status PENDIENTE; subtotal 20.00; discount 6.00; igv 2.52; shipping 12.00; total 28.52 |
| TC-105 | HU-02B / AC-04; HU-02B / AC-09 | Evaluar el envío gratuito con el descuento ya redondeado | Límite | BVA | P01 cambió a 100.04 con 10% de descuento y P08 cambió a 109.96 sin descuento; 1 unidad de cada uno en el carrito | 1. Enviar GET /cart/summary | Descuento sin redondear 10.004; neto sin redondear 199.996 | HTTP 200; subtotal 210.00; discount 10.00; igv 36.00; shipping 0.00; total 236.00; el total no es 248.00 |
| TC-106 | HU-02B / AC-03; HU-02B / AC-10 | Permitir que el redondeo supere el tope por menos de un céntimo | Límite | BVA | El descuento de P22 cambió de 10% a 31%; 1 unidad de P22 en el carrito | 1. Enviar GET /cart/summary | P22 a S/ 33.35; 30% del subtotal sin redondear 10.005 | HTTP 200; subtotal 33.35; discount 10.01; igv 4.20; shipping 12.00; total 39.54 |
| TC-051 | HU-02B / AC-08; HU-03 / AC-02 | Avisar cuando el precio sube | Negativo | EP | 1 unidad de P01 en el carrito; el cliente vio un total de 130.00; después el precio de P01 subió de 100.00 a 120.00 | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /cart. 4. Consultar GET /cart/summary | expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1 | HTTP 409; code PRICE_CHANGED; no se crea el pedido; el carrito conserva P01 con quantity 1; la respuesta incluye P01 con unitPrice "120.00" y amounts.total "153.60", igual que GET /cart/summary; el stock de P01 sigue en 10 |
| TC-052 | HU-02B / AC-08; HU-03 / AC-02 | Avisar cuando el precio baja | Negativo | EP | 1 unidad de P01 en el carrito; el cliente vio un total de 130.00; después el precio de P01 bajó de 100.00 a 80.00 | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /cart/summary | expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1 | HTTP 409; code PRICE_CHANGED; no se crea el pedido; la respuesta incluye P01 con unitPrice "80.00" y amounts.total "106.40", igual que GET /cart/summary |

### HU-03: Pedidos

| ID | Trazabilidad | Título | Tipo | Técnica | Precondiciones | Pasos | Datos de Entrada | Resultado Esperado |
|---|---|---|---|---|---|---|---|---|
| TC-053 | HU-03 / AC-01 | Rechazar un pedido con el carrito vacío | Negativo | EP | Carrito vacío; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders | expectedTotal=0.00; expectedPrices=[]; shippingAddress=D1 | HTTP 422; code EMPTY_CART; mensaje "El carrito no contiene productos."; el historial sigue vacío |
| TC-054 | HU-03 / AC-02 | Crear el pedido al confirmar el importe actualizado | Positivo | Flujo E2E | 1 unidad de P01 en el carrito; el cliente vio un total de 130.00; después el precio de P01 subió de 100.00 a 120.00 | 1. Enviar POST /orders con el total anterior. 2. Consultar GET /cart/summary. 3. Enviar POST /orders con el total nuevo y otra clave | Paso 1: expectedTotal=130.00; expectedPrices=P01:100.00. Paso 3: expectedTotal=153.60; expectedPrices=P01:120.00; shippingAddress=D1 en ambos pasos | Paso 1: HTTP 409, code PRICE_CHANGED. Paso 2: total 153.60. Paso 3: HTTP 201, total 153.60 |
| TC-055 | HU-03 / AC-03 | Crear un pedido con todo el stock disponible | Límite | BVA | Carrito: P04×3; P04 con stock 3 | 1. Enviar POST /orders. 2. Consultar GET /products/P04 | expectedTotal=189.00; expectedPrices=P04:50.00; shippingAddress=D1 | HTTP 201; status PENDIENTE; P04 queda con stock 0 y availability AGOTADO |
| TC-056 | HU-03 / AC-03 | Rechazar el pedido completo si falta stock de un producto | Límite | BVA | Carrito: P01×1, P04×3; después el stock de P04 bajó de 3 a 2 | 1. Enviar POST /orders. 2. Consultar GET /products/P01 y GET /products/P04. 3. Consultar GET /cart | expectedTotal=295.00; expectedPrices=P01:100.00, P04:50.00; shippingAddress=D1 | HTTP 409; code INSUFFICIENT_STOCK; P01 sigue con stock 10 y P04 con 2; el carrito se conserva |
| TC-057 | HU-03 / AC-03; HU-03 / AC-07 | Vender la última unidad a un solo cliente | Negativo | Tabla de Decisión | P21 con stock 1; A y B tienen 1 unidad de P21 en sus carritos | 1. Enviar POST /orders con A y con B al mismo tiempo. 2. Consultar GET /products/P21 | expectedTotal=82.80 en ambas; claves K-A01 y K-B01; expectedPrices=P21:60.00; shippingAddress=D1 | Una respuesta es HTTP 201 y la otra HTTP 409 con code INSUFFICIENT_STOCK; P21 queda con stock 0, nunca negativo |
| TC-058 | HU-03 / AC-04 | Crear un pedido con sus datos completos | Positivo | Flujo E2E | Carrito: P01×2, P03×1 | 1. Enviar POST /orders | expectedTotal=278.48; expectedPrices=P01:100.00, P03:40.00; shippingAddress=D1 | HTTP 201; id con formato UUID; status PENDIENTE; items P01 con quantity 2 y P03 con quantity 1; subtotal 240.00; discount 4.00; igv 42.48; shipping 0.00; total 278.48 |
| TC-059 | HU-03 / AC-08 | Reservar el stock y vaciar el carrito al crear el pedido | Positivo | Flujo E2E | Carrito: P01×2, P03×1; P01 con stock 10 y P03 con stock 5 | 1. Enviar POST /orders. 2. Consultar GET /products/P01 y GET /products/P03. 3. Consultar GET /cart | expectedTotal=278.48; expectedPrices=P01:100.00, P03:40.00; shippingAddress=D1 | HTTP 201; P01 queda con stock 8 y P03 con 4; el carrito queda vacío |
| TC-060 | HU-03 / AC-05; HU-03 / AC-06 | Devolver el pedido original en un reintento | Positivo | EP | Carrito: P01×1; A no tiene pedidos | 1. Enviar POST /orders. 2. Repetir la misma solicitud. 3. Consultar GET /orders. 4. Consultar GET /products/P01 | Idempotency-Key=K-001, expectedTotal=130.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1 | Paso 1: HTTP 201. Paso 2: HTTP 200 con el mismo id. El historial tiene 1 pedido; P01 queda con stock 9 |
| TC-061 | HU-03 / AC-05 | Crear un solo pedido con dos solicitudes simultáneas | Negativo | EP | Carrito: P01×1; A no tiene pedidos | 1. Enviar 2 POST /orders al mismo tiempo. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | Idempotency-Key=K-002, expectedTotal=130.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1 | Ambas respuestas tienen el mismo id: una HTTP 201 y otra HTTP 200; el historial tiene 1 pedido; P01 queda con stock 9 |
| TC-062 | HU-03 / AC-05 | Rechazar una solicitud sin clave de idempotencia | Negativo | EP | Carrito: P01×1; A no tiene pedidos | 1. Enviar POST /orders sin la cabecera Idempotency-Key. 2. Consultar GET /orders | Idempotency-Key: ausente; expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1 | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío |
| TC-063 | HU-03 / AC-07 | Deshacer todo si falla la creación | Negativo | EP | Carrito: P01×2; P01 con stock 10; fallo simulado de la base de datos después de reservar el stock | 1. Enviar POST /orders. 2. Retirar el fallo. 3. Consultar GET /orders, GET /products/P01 y GET /cart | expectedTotal=236.00; expectedPrices=P01:100.00; shippingAddress=D1 | HTTP 500; code INTERNAL_ERROR; no hay pedido; P01 sigue con stock 10; el carrito conserva P01 con quantity 2 |
| TC-064 | HU-03 / AC-09 | Consultar el detalle de un pedido propio | Positivo | EP | A tiene el pedido O1: 1 unidad de P01, total 130.00, PENDIENTE | 1. Enviar GET /orders/{id de O1} | id de O1; cliente ana.perez@dominio.com | HTTP 200; id de O1; P01 con quantity 1; total "130.00"; status PENDIENTE |
| TC-065 | HU-03 / AC-10 | Ocultar el pedido de otro cliente | Negativo | EP | El pedido O2 pertenece a B | 1. Enviar GET /orders/{id de O2} con la credencial de A | id de O2; cliente ana.perez@dominio.com | HTTP 404; code ORDER_NOT_FOUND; mensaje "El pedido no fue encontrado."; no se muestra ningún dato de O2 |
| TC-066 | HU-03 / AC-10 | Consultar un pedido inexistente | Negativo | EP | No existe un pedido con el id indicado | 1. Enviar GET /orders/00000000-0000-4000-8000-000000000000 | orderId=00000000-0000-4000-8000-000000000000 | HTTP 404; code ORDER_NOT_FOUND; mensaje "El pedido no fue encontrado." |
| TC-067 | HU-03 / AC-09 | Rechazar la consulta de un pedido sin credencial | Negativo | EP | A tiene el pedido O1 | 1. Enviar GET /orders/{id de O1} sin la cabecera Authorization | Authorization: ausente | HTTP 401; code UNAUTHORIZED; no se muestra ningún dato de O1 |
| TC-068 | HU-03 / AC-12 | Mantener pendiente un pedido antes del vencimiento | Límite | BVA | A tiene un pedido PENDIENTE de 2 unidades de P01; P01 con stock 8 | 1. Adelantar el reloj. 2. Consultar el pedido. 3. Consultar GET /products/P01 | 29 min 59 s desde la creación | status PENDIENTE; P01 con stock 8 |
| TC-069 | HU-03 / AC-11; HU-03 / AC-12 | Cancelar un pedido al cumplir 30 minutos | Límite | BVA | A tiene un pedido PENDIENTE de 2 unidades de P01; P01 con stock 8 | 1. Adelantar el reloj. 2. Consultar el pedido. 3. Consultar GET /products/P01 | 30 min 0 s desde la creación | status CANCELADO; P01 con stock 10 |
| TC-070 | HU-03 / AC-12; HU-03 / AC-13 | Devolver el stock una sola vez | Límite | BVA | A tiene un pedido PENDIENTE de 2 unidades de P01; P01 con stock 8 | 1. Adelantar el reloj. 2. Ejecutar el proceso de vencimiento 2 veces. 3. Consultar el pedido. 4. Consultar GET /products/P01 | 30 min 1 s desde la creación | status CANCELADO; P01 con stock 10, no 12 |
| TC-071 | HU-03 / AC-11 | No cancelar un pedido confirmado | Negativo | Tabla de Decisión | A tiene un pedido CONFIRMADO de 2 unidades de P01, preparado en los datos; P01 con stock 8 | 1. Adelantar el reloj. 2. Ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01 | 30 min 1 s desde la creación | status CONFIRMADO; P01 con stock 8 |
| TC-072 | HU-03 / AC-13 | No restaurar el carrito después de la cancelación | Positivo | Flujo E2E | Carrito: P01×2; P01 con stock 10 | 1. Enviar POST /orders. 2. Adelantar el reloj. 3. Consultar el pedido. 4. Consultar GET /cart | expectedTotal=236.00; 30 min 0 s desde la creación; expectedPrices=P01:100.00; shippingAddress=D1 | Paso 1: HTTP 201. Paso 3: status CANCELADO. Paso 4: el carrito sigue vacío |
| TC-083 | HU-03 / AC-15 | Rechazar la misma clave con datos distintos | Negativo | EP | A creó O1 (1 unidad de P01, total 130.00) con la clave K-003; P01 con stock 9; después A agregó 2 unidades de P01 al carrito | 1. Enviar POST /orders con la clave ya usada. 2. Consultar GET /orders. 3. Consultar GET /products/P01. 4. Consultar GET /cart | Idempotency-Key=K-003, expectedTotal=236.00; expectedPrices=P01:100.00; shippingAddress=D1 | HTTP 409; code IDEMPOTENCY_KEY_REUSED; mensaje "Esta solicitud ya se usó con otros datos. Genera una nueva."; el historial contiene solo O1; P01 sigue con stock 9; el carrito conserva P01 con quantity 2 |
| TC-092 | HU-02B / AC-08; HU-03 / AC-02 | Detectar cambios de precio que no alteran el total | Negativo | Tabla de Decisión | 1 unidad de P01 y 1 de P09 en el carrito; el cliente vio un total de 354.00; después P01 subió de 100.00 a 110.00 y P09 bajó de 200.00 a 190.00 | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /cart | expectedTotal=354.00; expectedPrices=P01:100.00, P09:200.00; shippingAddress=D1 | HTTP 409; code PRICE_CHANGED; la respuesta incluye P01 con unitPrice "110.00", P09 con unitPrice "190.00" y amounts.total "354.00"; no se crea el pedido; el carrito conserva ambos productos |
| TC-093 | HU-03 / AC-02 | Avisar cuando cambia el descuento y no el precio | Negativo | Tabla de Decisión | 1 unidad de P03 en el carrito; el cliente vio un total de 54.48; después el descuento de P03 bajó de 10% a 0% | 1. Enviar POST /orders. 2. Consultar GET /orders | expectedTotal=54.48; expectedPrices=P03:40.00; shippingAddress=D1 | HTTP 409; code PRICE_CHANGED; la respuesta incluye P03 con unitPrice "40.00" y amounts.total "59.20"; no se crea el pedido |
| TC-094 | HU-03 / AC-02 | Rechazar una solicitud sin los precios que vio el cliente | Negativo | EP | 1 unidad de P01 en el carrito; A no tiene pedidos | 1. Enviar POST /orders sin el campo expectedPrices. 2. Consultar GET /orders | expectedTotal=130.00; expectedPrices: ausente; shippingAddress=D1 | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío |
| TC-095 | HU-03 / AC-16 | Guardar la dirección de envío en el pedido | Positivo | Flujo E2E | Carrito: P01×1 | 1. Enviar POST /orders. 2. Enviar GET /orders/{id del pedido creado} | expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1 | Paso 1: HTTP 201. Paso 2: HTTP 200; shippingAddress con addressLine "Av. Larco 123", district "Miraflores" y phone "987654321" |
| TC-096 | HU-03 / AC-16 | Rechazar un pedido sin dirección de envío | Negativo | EP | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress: ausente | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-097 | HU-03 / AC-16 | Rechazar una dirección vacía | Límite | BVA | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="", district="Miraflores", phone="987654321" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-098 | HU-03 / AC-16 | Rechazar un distrito vacío | Límite | BVA | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="", phone="987654321" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-099 | HU-03 / AC-16 | Rechazar un teléfono de 8 dígitos | Límite | BVA | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Miraflores", phone="98765432" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-100 | HU-03 / AC-16 | Rechazar un teléfono de 10 dígitos | Límite | BVA | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Miraflores", phone="9876543210" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-101 | HU-03 / AC-16 | Rechazar un teléfono que no empieza con 9 | Negativo | EP | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Miraflores", phone="887654321" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-102 | HU-03 / AC-16 | Aceptar una dirección de 150 caracteres | Límite | BVA | Carrito: P01×1 | 1. Enviar POST /orders | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine=letra "A" repetida 150 veces, district="Miraflores", phone="987654321" | HTTP 201; el pedido guarda los 150 caracteres |
| TC-103 | HU-03 / AC-16 | Rechazar una dirección de 151 caracteres | Límite | BVA | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine=letra "A" repetida 151 veces, district="Miraflores", phone="987654321" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-104 | HU-03 / AC-15 | Rechazar la misma clave con otra dirección | Negativo | EP | A creó O1 (1 unidad de P01, total 130.00, dirección D1) con la clave K-004; P01 con stock 9 | 1. Enviar POST /orders con la clave ya usada. 2. Consultar GET /orders. 3. Consultar el detalle de O1 | Idempotency-Key=K-004, expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D2 | HTTP 409; code IDEMPOTENCY_KEY_REUSED; el historial contiene solo O1; O1 conserva la dirección D1 |
| TC-107 | HU-03 / AC-02; HU-03 / AC-17 | Reutilizar la clave con datos corregidos después de un rechazo | Positivo | Flujo E2E | 1 unidad de P01 en el carrito; A no tiene pedidos; el cliente vio un total de 130.00; después el precio de P01 subió de 100.00 a 120.00 | 1. Enviar POST /orders con el total anterior. 2. Enviar POST /orders con el total nuevo y la misma clave. 3. Consultar GET /orders | Idempotency-Key=K-005 en ambos pasos. Paso 1: expectedTotal=130.00; expectedPrices=P01:100.00. Paso 2: expectedTotal=153.60; expectedPrices=P01:120.00; shippingAddress=D1 en ambos pasos | Paso 1: HTTP 409, code PRICE_CHANGED. Paso 2: HTTP 201, total 153.60. Paso 3: hay exactamente 1 pedido |
| TC-108 | HU-03 / AC-07; HU-03 / AC-17 | Reutilizar la clave después de un error interno | Positivo | Flujo E2E | Carrito: P01×2; P01 con stock 10; A no tiene pedidos; fallo simulado de la base de datos después de reservar el stock | 1. Enviar POST /orders. 2. Retirar el fallo. 3. Repetir la misma solicitud. 4. Consultar GET /orders y GET /products/P01 | Idempotency-Key=K-006, expectedTotal=236.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1 | Paso 1: HTTP 500, code INTERNAL_ERROR. Paso 3: HTTP 201. Paso 4: hay exactamente 1 pedido y P01 queda con stock 8 |
| TC-109 | HU-03 / AC-10; HU-03 / AC-18 | Separar las claves de dos clientes | Negativo | EP | Carrito de A: 1 unidad de P01. Carrito de B: 1 unidad de P06. Ninguno tiene pedidos | 1. Enviar POST /orders con la credencial de A. 2. Enviar POST /orders con la credencial de B. 3. Consultar GET /orders con cada credencial | Idempotency-Key=K-007 en ambas; A: expectedTotal=130.00, expectedPrices=P01:100.00; B: expectedTotal=35.60, expectedPrices=P06:20.00; shippingAddress=D1 | Pasos 1 y 2: HTTP 201 con ids distintos. Paso 3: cada cliente ve solo su pedido |
| TC-110 | HU-03 / AC-18 | Usar la misma clave en el carrito y en el pedido | Positivo | EP | Carrito vacío; P01 con stock 10 | 1. Enviar POST /cart/items. 2. Enviar POST /orders | Idempotency-Key=K-008 en ambas; paso 1: productId=P01, quantity=1; paso 2: expectedTotal=130.00, expectedPrices=P01:100.00, shippingAddress=D1 | Paso 1: HTTP 200. Paso 2: HTTP 201; total 130.00 |
| TC-111 | HU-03 / AC-02; HU-03 / AC-03; HU-03 / AC-19 | Informar primero el cambio de precio cuando también falta stock | Negativo | Tabla de Decisión | 3 unidades de P04 en el carrito; A no tiene pedidos; el cliente vio un total de 189.00; después el precio de P04 subió de 50.00 a 60.00 y su stock bajó de 3 a 2 | 1. Enviar POST /orders con el total anterior. 2. Enviar POST /orders con el total nuevo. 3. Consultar GET /orders | Paso 1: expectedTotal=189.00; expectedPrices=P04:50.00. Paso 2: expectedTotal=224.40; expectedPrices=P04:60.00; shippingAddress=D1 en ambos pasos | Paso 1: HTTP 409, code PRICE_CHANGED, P04 con unitPrice "60.00" y amounts.total "224.40". Paso 2: HTTP 409, code INSUFFICIENT_STOCK. Paso 3: no hay pedidos |
| TC-112 | HU-03 / AC-20 | Rechazar otro pedido mientras hay uno pendiente | Negativo | Tabla de Decisión | A tiene el pedido O1 PENDIENTE; 1 unidad de P06 en el carrito; P06 con stock 10 | 1. Enviar POST /orders con una clave nueva. 2. Consultar GET /orders. 3. Consultar GET /products/P06. 4. Consultar GET /cart | expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1 | HTTP 409; code PENDING_ORDER_EXISTS; mensaje "Ya tienes un pedido pendiente."; orderId igual al id de O1; el historial contiene solo O1; P06 sigue con stock 10; el carrito conserva P06 con quantity 1 |
| TC-113 | HU-03 / AC-12; HU-03 / AC-20 | Permitir otro pedido después de que vence el anterior | Positivo | Flujo E2E | A tiene el pedido O1 PENDIENTE; 1 unidad de P06 en el carrito | 1. Adelantar el reloj. 2. Consultar O1. 3. Enviar POST /orders | 30 min 0 s desde la creación de O1; expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1 | Paso 2: status CANCELADO. Paso 3: HTTP 201; status PENDIENTE; total 35.60 |
| TC-114 | HU-03 / AC-20 | Permitir otro pedido cuando el anterior está confirmado | Positivo | Tabla de Decisión | A tiene el pedido O1 CONFIRMADO, preparado en los datos; 1 unidad de P06 en el carrito | 1. Enviar POST /orders | expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1 | HTTP 201; status PENDIENTE; total 35.60 |
| TC-115 | HU-03 / AC-05; HU-03 / AC-20 | Crear un solo pedido con dos solicitudes simultáneas y claves distintas | Negativo | Tabla de Decisión | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar 2 POST /orders al mismo tiempo. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | Claves K-009 y K-010; expectedTotal=130.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1 | Una respuesta es HTTP 201 y la otra HTTP 409 con code PENDING_ORDER_EXISTS; el historial tiene 1 pedido; P01 queda con stock 9 |
| TC-117 | HU-03 / AC-16; HU-03 / AC-21 | Rechazar un distrito de otra ciudad | Negativo | EP | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Cayma", phone="987654321" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-118 | HU-03 / AC-16; HU-03 / AC-21 | Aceptar un envío al Callao | Positivo | EP | Carrito: P01×1 | 1. Enviar POST /orders. 2. Enviar GET /orders/{id del pedido creado} | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Callao", phone="987654321" | Paso 1: HTTP 201. Paso 2: HTTP 200; district "Callao" |
| TC-119 | HU-03 / AC-16; HU-03 / AC-21 | Aceptar un distrito de Lima con tildes | Positivo | EP | Carrito: P01×1 | 1. Enviar POST /orders. 2. Enviar GET /orders/{id del pedido creado} | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Jesús María", phone="987654321" | Paso 1: HTTP 201. Paso 2: HTTP 200; district "Jesús María" |
| TC-120 | HU-03 / AC-12; HU-03 / AC-22 | No cancelar un pedido con un pago iniciado a tiempo | Límite | BVA | A tiene un pedido PENDIENTE de 2 unidades de P01; P01 con stock 8; pago simulado | 1. Adelantar el reloj e iniciar el pago. 2. Adelantar el reloj y ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01 | Pago iniciado a los 29 min 59 s; vencimiento ejecutado a los 30 min 1 s; pago sin resultado | status PENDIENTE; P01 con stock 8 |
| TC-121 | HU-03 / AC-11; HU-03 / AC-22 | Confirmar un pedido cuyo pago se aprueba después de los 30 minutos | Positivo | Tabla de Decisión | A tiene un pedido PENDIENTE de 2 unidades de P01, con un pago simulado iniciado a los 29 min 59 s y sin resultado; P01 con stock 8 | 1. Adelantar el reloj. 2. Aprobar el pago. 3. Ejecutar el proceso de vencimiento. 4. Consultar el pedido. 5. Consultar GET /products/P01 | Pago aprobado a los 31 min | status CONFIRMADO; P01 con stock 8 |
| TC-122 | HU-03 / AC-13; HU-03 / AC-22 | Cancelar un pedido cuyo pago se rechaza después de los 30 minutos | Negativo | Tabla de Decisión | A tiene un pedido PENDIENTE de 2 unidades de P01, con un pago simulado iniciado a los 29 min 59 s y sin resultado; P01 con stock 8 | 1. Adelantar el reloj. 2. Rechazar el pago. 3. Consultar el pedido. 4. Consultar GET /products/P01 | Pago rechazado a los 31 min | status CANCELADO; P01 con stock 10 |
| TC-123 | HU-03 / AC-16; HU-03 / AC-21 | Rechazar un distrito de la región Lima fuera de Lima Metropolitana | Negativo | EP | Carrito: P01×1; P01 con stock 10; A no tiene pedidos | 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01 | expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Huaral", phone="987654321" | HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10 |
| TC-124 | HU-03 / AC-22 | Seguir esperando un pago antes del plazo máximo | Límite | BVA | A tiene un pedido PENDIENTE de 2 unidades de P01, con un pago simulado iniciado a los 29 min 59 s y sin resultado; P01 con stock 8 | 1. Adelantar el reloj. 2. Ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01 | 29 min 59 s desde el inicio del pago (59 min 58 s desde la creación) | status PENDIENTE; P01 con stock 8 |
| TC-125 | HU-03 / AC-13; HU-03 / AC-22 | Cancelar el pedido al cumplirse el plazo máximo del pago | Límite | BVA | A tiene un pedido PENDIENTE de 2 unidades de P01, con un pago simulado iniciado a los 29 min 59 s y sin resultado; P01 con stock 8 | 1. Adelantar el reloj. 2. Ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01 | 30 min 0 s desde el inicio del pago (59 min 59 s desde la creación) | status CANCELADO; P01 con stock 10 |

### HU-04: Historial

| ID | Trazabilidad | Título | Tipo | Técnica | Precondiciones | Pasos | Datos de Entrada | Resultado Esperado |
|---|---|---|---|---|---|---|---|---|
| TC-073 | HU-04 / AC-01; HU-04 / AC-07 | Mostrar únicamente los pedidos propios | Positivo | EP | A tiene el pedido O1; B tiene el pedido O4 | 1. Enviar GET /orders con la credencial de A. 2. Enviar GET /orders con la credencial de B | Clientes ana.perez@dominio.com y luis.rojas@dominio.com | HTTP 200 en ambas; A ve solo O1 y B ve solo O4 |
| TC-074 | HU-04 / AC-02 | Incluir pedidos en todos los estados | Positivo | EP | A tiene O1 CANCELADO, O2 CONFIRMADO y O3 PENDIENTE | 1. Enviar GET /orders | page=1 | HTTP 200; totalItems 3; O1 CANCELADO, O2 CONFIRMADO y O3 PENDIENTE |
| TC-075 | HU-04 / AC-03 | Verificar los datos de cada pedido | Positivo | EP | A tiene el pedido O1: total 130.00, PENDIENTE, creado el 2026-12-10T10:30:00-05:00 | 1. Enviar GET /orders | page=1 | HTTP 200; O1 muestra su id, createdAt equivalente a 2026-12-10T10:30:00-05:00, amounts.total "130.00" y status PENDIENTE |
| TC-076 | HU-04 / AC-04 | Ordenar del pedido más reciente al más antiguo | Positivo | EP | A tiene O1 del 2026-12-01, O2 del 2026-12-05 y O3 del 2026-12-10 | 1. Enviar GET /orders | page=1 | HTTP 200; el orden es O3, O2, O1 |
| TC-077 | HU-04 / AC-05 | Mostrar una sola página con 5 pedidos | Límite | BVA | A tiene 5 pedidos | 1. Enviar GET /orders | page=1 | HTTP 200; 5 pedidos; totalItems 5; totalPages 1 |
| TC-078 | HU-04 / AC-05 | Pasar a una segunda página con 6 pedidos | Límite | BVA | A tiene 6 pedidos, O1 el más antiguo y O6 el más reciente | 1. Enviar GET /orders con page=1. 2. Enviar GET /orders con page=2 | page=1 y page=2 | HTTP 200 en ambas; la página 1 muestra O6 a O2 y la 2 solo O1; totalPages 2 |
| TC-079 | HU-04 / AC-05 | Consultar una página posterior a la última | Límite | BVA | A tiene 6 pedidos | 1. Enviar GET /orders | page=3 | HTTP 200; `items` es []; totalPages 2 |
| TC-080 | HU-04 / AC-05 | Rechazar la página 0 | Límite | BVA | A tiene 6 pedidos | 1. Enviar GET /orders | page=0 | HTTP 400; code INVALID_PARAMETER |
| TC-081 | HU-04 / AC-06 | Mostrar una lista vacía sin pedidos | Límite | BVA | A no tiene pedidos | 1. Enviar GET /orders | page=1 | HTTP 200; `items` es []; totalItems 0; totalPages 0 |
| TC-082 | HU-04 / AC-07 | Rechazar la consulta del historial sin credencial | Negativo | EP | A tiene el pedido O1 | 1. Enviar GET /orders sin la cabecera Authorization | Authorization: ausente | HTTP 401; code UNAUTHORIZED; la respuesta no contiene `items` |

---

## 4. Prueba de rendimiento

No es un caso funcional, por lo que no está en la matriz ni en el CSV.

| Elemento | PERF-01 |
|---|---|
| Origen | Consideración general 7: p95 ≤ 2 segundos |
| Carga | 50 usuarios concurrentes durante 10 minutos |
| Subida | 1 minuto hasta llegar a 50 usuarios; no se incluye en la medición |
| Distribución | 70% catálogo, 20% carrito y 10% pedidos e historial |
| Operaciones | `GET /products`, `GET /products/{productId}`, `POST /cart/items`, `GET /cart/summary`, `POST /orders` y `GET /orders` |
| Medición | p95 por operación. Un p95 global puede ocultar una operación lenta |
| Aprobación | El p95 de cada operación es menor o igual a 2 segundos y el porcentaje de errores es menor o igual a 1% |
| Errores | Respuestas HTTP 5xx, solicitudes sin respuesta y cualquier código distinto del esperado |
| Datos | 1000 productos en el catálogo, 50 clientes a la vez y stock suficiente para que los pedidos no se rechacen por falta de unidades. Como cada cliente puede tener un solo pedido `PENDIENTE`, cada `POST /orders` debe usar un cliente sin pedidos pendientes |
