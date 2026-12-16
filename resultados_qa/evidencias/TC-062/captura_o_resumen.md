# TC-062: Rechazar una solicitud sin clave de idempotencia

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-05
- **Riesgo:** Solicitud sin clave de control (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /orders sin la cabecera Idempotency-Key. 2. Consultar GET /orders
- **Datos de entrada:** Idempotency-Key: ausente; expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER; el historial sigue vacío
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 400 INVALID_PARAMETER; GET /orders → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
