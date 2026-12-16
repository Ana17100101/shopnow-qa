# Sesiones exploratorias: ShopNow

Tres sesiones de 60 minutos con 16 hipótesis que los 125 casos formales no cubren. Se basan en los riesgos P1 de `Estrategia de riesgo - ShopNow.md` y en el contrato API v1.6.0. **Están preparadas, no ejecutadas.**

## 1. Sesiones

| Sesión | Explorar | Con | Para descubrir | Cobertura |
|---|---|---|---|---|
| SBTM-001 (60 min) | Creación de pedidos y reintentos | Un cliente impaciente con una red inestable | Pedidos duplicados, respuestas de otro cliente o solicitudes que no se pueden reintentar | HYP-02, HYP-04, HYP-05 y HYP-06 |
| SBTM-002 (60 min) | Stock, carrito y vencimiento | Dos clientes que compran a la vez y desde varios dispositivos | Stock incorrecto, productos perdidos y bloqueos | HYP-08 a HYP-13 |
| SBTM-003 (60 min) | Importes, datos y acceso | Un cliente que altera las solicitudes | Importes incorrectos, datos dañados y accesos indebidos | HYP-16 a HYP-21 |

### Antes de empezar
- Usa solo el ambiente de pruebas y datos ficticios.
- Carga los datos de la sección 1.1 de `Casos de prueba - ShopNow.md` y restáuralos después de cada hipótesis.
- Prepara las credenciales de los clientes A y B, el control del reloj y la simulación de fallos.
- Para las solicitudes simultáneas, usa una herramienta que las envíe en paralelo, por ejemplo JMeter o k6.
- Salvo que se indique otra cosa, cada pedido usa la dirección D1, los precios vigentes y una `Idempotency-Key` nueva.
- Los importes dependen de las reglas de IGV y envío que deben confirmar Contabilidad y Legal.

## 2. Hipótesis
Todos los fallos de estas tablas incumplen una regla definida, así que se registran como **Bug**. Si encuentras un comportamiento sin regla, regístralo como **Duda**.

### SBTM-001: Pedidos y reintentos

| ID | Dimensión | Hipótesis | Experimento | Señal de fallo | Tipo |
|---|---|---|---|---|---|
| HYP-02 | Operación | Si la red se corta antes de la respuesta, el reintento podría crear otro pedido o fallar porque el carrito ya está vacío | Con P01×1, enviar `POST /orders`, cortar la conexión y repetir con la misma clave y los mismos datos | Hay 2 pedidos, o el reintento devuelve `EMPTY_CART` | Bug |
| HYP-04 | Datos | Si el reintento cambia solo el formato del JSON, podría rechazarse como una solicitud distinta | Repetir un pedido con la misma clave, los mismos valores y los campos en otro orden | Devuelve `IDEMPOTENCY_KEY_REUSED` en lugar de 200 con el mismo id | Bug |
| HYP-05 | Función | Si se reintenta agregar un producto, la cantidad podría sumarse dos veces | Enviar dos veces `POST /cart/items` con P01, cantidad 2 y la misma clave | El carrito tiene 4 unidades en lugar de 2 | Bug |
| HYP-06 | Tiempo | Si se reintenta un pedido ya vencido, podría crearse otro o reservarse stock de nuevo | Crear un pedido con P01×1, adelantar el reloj 31 minutos y repetir con la misma clave | Hay un pedido nuevo, cambia el id o P01 no tiene stock 10. Lo correcto es 200 con el mismo id y estado `CANCELADO` | Bug |

### SBTM-002: Stock, carrito y vencimiento

| ID | Dimensión | Hipótesis | Experimento | Señal de fallo | Tipo |
|---|---|---|---|---|---|
| HYP-08 | Tiempo | Si se agregan unidades desde dos dispositivos a la vez, podría superarse el máximo de 5 | Con el carrito vacío, enviar a la vez 2 `POST /cart/items` con P01, cantidad 3 y claves distintas | P01 queda con 6 unidades. Lo correcto es un 200, un 422 `MAX_QUANTITY_EXCEEDED` y 3 unidades | Bug |
| HYP-09 | Tiempo | Si se agrega un producto mientras se crea el pedido, podría perderse al vaciar el carrito | Con P01×1 en el carrito, enviar a la vez `POST /orders` para P01 y `POST /cart/items` con P06×1. Repetir 10 veces, restaurando los datos | P06 no está ni en el carrito ni en el pedido, o el pedido incluye P06 sin que el cliente lo haya confirmado | Bug |
| HYP-10 | Estructura | Si dos clientes compran los mismos productos en orden inverso, podrían bloquearse entre sí | A agrega P01 y luego P06; B agrega P06 y luego P01, 1 unidad de cada uno. Crear ambos pedidos a la vez. Repetir 5 rondas sin restaurar los datos; entre rondas, marcar los pedidos como `CONFIRMADO` en la base de datos para que el límite de un pedido `PENDIENTE` no los bloquee | Aparece un 500 o 504, o P01 y P06 no terminan con stock 0 | Bug |
| HYP-11 | Tiempo | Si un pedido vence mientras otro cliente compra la misma unidad, el stock podría quedar mal | A y B agregan P21×1 y A crea su pedido. Al cumplirse 30 minutos, ejecutar el vencimiento y enviar el pedido de B a la vez | El stock es negativo, o no coincide: debe ser 0 si B recibe 201 y 1 si recibe 409 | Bug |
| HYP-12 | Operación | Si el precio cambia después de la compra, el pedido podría mostrar el precio nuevo | Crear un pedido con P01×1, subir el precio a 120.00 y consultar su detalle | El pedido ya no muestra el precio 100.00 y el total 130.00 | Bug |
| HYP-13 | Plataforma | Si el servidor usa otra zona horaria, el vencimiento podría calcularse mal cerca de la medianoche | Crear un pedido a las 23:45, hora de Perú, y revisar `createdAt`, `expiresAt` y el estado a los 29 y 30 minutos | `expiresAt` no equivale a las 00:15 del día siguiente, hora de Perú, o el pedido vence en otro momento | Bug |

### SBTM-003: Importes, datos y acceso

| ID | Dimensión | Hipótesis | Experimento | Señal de fallo | Tipo |
|---|---|---|---|---|---|
| HYP-16 | Operación | Si la cantidad cambia en otro dispositivo, podría crearse un pedido con un importe que el cliente no vio | Con P01×1 y un total visto de 130.00, cambiar la cantidad a 2 desde otra sesión y enviar el pedido con `expectedTotal=130.00` | Se crea el pedido. Lo correcto es 409 `PRICE_CHANGED` con un total de 236.00 | Bug |
| HYP-17 | Datos | Si un producto se repite en `expectedPrices`, podría validarse solo uno de los precios | Con P01×1, enviar P01 dos veces, con 100.00 y con 1.00 | Se crea el pedido. Lo correcto es 400 `INVALID_PARAMETER` | Bug |
| HYP-18 | Datos | Si la dirección lleva caracteres especiales, podría guardarse dañada o causar un error | Crear un pedido con `addressLine` igual a `Av. O'Higgins 100 <b>Dpto. 2</b> 😀` y consultar su detalle | Devuelve 500 o el texto guardado es distinto del enviado | Bug |
| HYP-19 | Plataforma | Si el cliente HTTP usa otro idioma, los importes podrían cambiar de formato | Consultar `GET /cart/summary` con `Accept-Language: es-PE`, `es-ES` y `en-US` | Un importe usa coma decimal o separador de miles | Bug |
| HYP-20 | Función | Si se envía el identificador de otro cliente, el sistema podría usarlo en lugar de la credencial | Con la credencial de A, añadir `customerId` de B en el cuerpo de `POST /orders` y en la URL de `GET /cart` | El pedido se crea, o se muestra el carrito de B. Lo correcto en el pedido es 400 | Bug |
| HYP-21 | Función | Si la credencial está vencida o alterada, podría seguir aceptándose | Enviar `GET /cart` y `POST /orders` con un token vencido y con otro al que se le cambió un carácter de la firma | Alguna respuesta no es 401 `UNAUTHORIZED` | Bug |

### Si falta tiempo
Empieza cada sesión por las hipótesis de mayor riesgo:
- **SBTM-001:** HYP-02 y HYP-05.
- **SBTM-002:** HYP-08, HYP-09 y HYP-11.
- **SBTM-003:** HYP-16, HYP-20 y HYP-21.

## 3. Reglas resueltas y pendiente
Seis reglas quedaron definidas. Cinco hipótesis pasaron a casos formales y se retiraron de las sesiones; por eso faltan sus números.

| Regla | Antes | Caso formal |
|---|---|---|
| El envío gratuito se evalúa con el descuento ya redondeado | HYP-14 | TC-105 |
| El redondeo puede superar el tope del 30% por menos de un céntimo | HYP-15 | TC-106 |
| Una clave puede reutilizarse después de un error | HYP-07 | TC-107 y TC-108 |
| La clave es única por cliente y por operación | HYP-03 | TC-109 y TC-110 |
| Si cambió un precio y también falta stock, se informa primero el cambio de precio | Sin hipótesis | TC-111 |
| Cada cliente puede tener un solo pedido `PENDIENTE` | HYP-01 | TC-112 a TC-115 |

**Pendiente para el Tech Lead:** ¿`P1` y `P01` son productos distintos? El contrato admite ambos formatos. Sus ejemplos ya usan siempre dos dígitos.
## 4. Hoja de sesión
Copia esta hoja para cada sesión.

- **ID de sesión:** `SBTM-00_`
- **Tester:** `[Nombre]`
- **Fecha y hora de inicio:** `[AAAA-MM-DD HH:MM]`
- **Ambiente y versión:** `[URL y versión]`
- **Tiempo:** pruebas `__%`, investigación de defectos `__%`, preparación `__%` (debe sumar 100%)

### Resultado por hipótesis
| Hipótesis | Resultado (Falla / No falla / No ejecutada) | Hallazgo relacionado |
|---|---|---|
| HYP-__ | | |

### Notas
| Hora | Qué hice | Qué observé |
|---|---|---|
| | | |

### Defectos confirmados
| ID | Severidad | Descripción | Pasos para reproducirlo | Resultado esperado y obtenido | Evidencia |
|---|---|---|---|---|---|
| BUG-01 | | | | | `[Solicitud y respuesta, sin el token]` |

### Dudas funcionales
| ID | Pregunta | Qué se observó | Quién responde |
|---|---|---|---|
| DUDA-01 | | | |

### Mejoras de uso
| ID | Propuesta | Motivo |
|---|---|---|
| MEJORA-01 | | |

### Cierre
- **Áreas sospechosas para otra sesión:** `[...]`
- **Hallazgos que deben convertirse en casos formales:** `[...]`
