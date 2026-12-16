# TC-112: Rechazar otro pedido mientras hay uno pendiente

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-20
- **Riesgo:** Un solo pedido pendiente por cliente (P1)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar POST /orders con una clave nueva. 2. Consultar GET /orders. 3. Consultar GET /products/P06. 4. Consultar GET /cart
- **Datos de entrada:** expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1
- **Resultado esperado:** HTTP 409; code PENDING_ORDER_EXISTS; mensaje "Ya tienes un pedido pendiente."; orderId igual al id de O1; el historial contiene solo O1; P06 sigue con stock 10; el carrito conserva P06 con quantity 1
- **Resultado obtenido:** … GET /products/P01 → 200; POST /cart/items → 200; POST /orders → 409 PENDING_ORDER_EXISTS; GET /orders → 200; GET /products/P06 → 200; GET /cart → 200. 9 de 9 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Respuesta: message | Ya tienes un pedido pendiente. | Ya tienes un pedido pendiente. | Correcto |
| orderId | 7b14d9cb-aeb6-4edf-b7f2-28c8927a2916 | 7b14d9cb-aeb6-4edf-b7f2-28c8927a2916 | Correcto |
| Historial | 7b14d9cb-aeb6-4edf-b7f2-28c8927a2916 | 7b14d9cb-aeb6-4edf-b7f2-28c8927a2916 | Correcto |
| Stock de P06 | 10 | 10 | Correcto |
| Carrito de A | P06×1 | P06×1 | Correcto |
