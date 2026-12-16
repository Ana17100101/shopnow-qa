# TC-059: Reservar el stock y vaciar el carrito al crear el pedido

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-08
- **Riesgo:** Stock y transacción al crear el pedido (P1)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /products/P01 y GET /products/P03. 3. Consultar GET /cart
- **Datos de entrada:** expectedTotal=278.48; expectedPrices=P01:100.00, P03:40.00; shippingAddress=D1
- **Resultado esperado:** HTTP 201; P01 queda con stock 8 y P03 con 4; el carrito queda vacío
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /products/P03 → 200; GET /cart → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Stock de P03 | 4 | 4 | Correcto |
| Carrito de A | vacío | vacío | Correcto |
