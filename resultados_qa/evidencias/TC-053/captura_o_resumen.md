# TC-053: Rechazar un pedido con el carrito vacío

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-01
- **Riesgo:** Condiciones para crear el pedido (P2)
- **Tiempo:** 6 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /orders
- **Datos de entrada:** expectedTotal=0.00; expectedPrices=[]; shippingAddress=D1
- **Resultado esperado:** HTTP 422; code EMPTY_CART; mensaje "El carrito no contiene productos."; el historial sigue vacío
- **Resultado obtenido:** POST /orders → 422 EMPTY_CART; GET /orders → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | EMPTY_CART | EMPTY_CART | Correcto |
| Respuesta: message | El carrito no contiene productos. | El carrito no contiene productos. | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
