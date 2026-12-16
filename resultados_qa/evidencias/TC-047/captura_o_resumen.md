# TC-047: Rechazar un subtotal de S/ 19.99

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-02; HU-03 / AC-01
- **Riesgo:** Condiciones para crear el pedido (P2)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /orders
- **Datos de entrada:** expectedTotal=35.59; expectedPrices=P05:19.99; shippingAddress=D1
- **Resultado esperado:** HTTP 422; code MINIMUM_NOT_REACHED; mensaje "El importe mínimo de compra es S/ 20.00."; no se crea el pedido
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 422 MINIMUM_NOT_REACHED; GET /orders → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | MINIMUM_NOT_REACHED | MINIMUM_NOT_REACHED | Correcto |
| Respuesta: message | El importe mínimo de compra es S/ 20.00. | El importe mínimo de compra es S/ 20.00. | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
