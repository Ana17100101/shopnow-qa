# TC-063: Deshacer todo si falla la creación

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-07
- **Riesgo:** Stock y transacción al crear el pedido (P1)
- **Tiempo:** 15 ms
- **Pasos:** 1. Enviar POST /orders. 2. Retirar el fallo. 3. Consultar GET /orders, GET /products/P01 y GET /cart
- **Datos de entrada:** expectedTotal=236.00; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** HTTP 500; code INTERNAL_ERROR; no hay pedido; P01 sigue con stock 10; el carrito conserva P01 con quantity 2
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 500 INTERNAL_ERROR; GET /orders → 200; GET /products/P01 → 200; GET /cart → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 500 | 500 | Correcto |
| Respuesta: code | INTERNAL_ERROR | INTERNAL_ERROR | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
| Carrito de A | P01×2 | P01×2 | Correcto |
