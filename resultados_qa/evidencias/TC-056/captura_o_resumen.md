# TC-056: Rechazar el pedido completo si falta stock de un producto

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-03
- **Riesgo:** Stock y transacción al crear el pedido (P1)
- **Tiempo:** 14 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /products/P01 y GET /products/P04. 3. Consultar GET /cart
- **Datos de entrada:** expectedTotal=295.00; expectedPrices=P01:100.00, P04:50.00; shippingAddress=D1
- **Resultado esperado:** HTTP 409; code INSUFFICIENT_STOCK; P01 sigue con stock 10 y P04 con 2; el carrito se conserva
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; POST /orders → 409 INSUFFICIENT_STOCK; GET /products/P01 → 200; GET /products/P04 → 200; GET /cart → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
| Stock de P04 | 2 | 2 | Correcto |
| Carrito de A | P01×1, P04×3 | P01×1, P04×3 | Correcto |
