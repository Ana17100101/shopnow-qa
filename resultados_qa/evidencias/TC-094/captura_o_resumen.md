# TC-094: Rechazar una solicitud sin los precios que vio el cliente

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-02
- **Riesgo:** Condiciones para crear el pedido (P2)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar POST /orders sin el campo expectedPrices. 2. Consultar GET /orders
- **Datos de entrada:** expectedTotal=130.00; expectedPrices: ausente; shippingAddress=D1
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER; el historial sigue vacío
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 400 INVALID_PARAMETER; GET /orders → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
