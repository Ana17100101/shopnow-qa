# TC-083: Rechazar la misma clave con datos distintos

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-15
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 19 ms
- **Pasos:** 1. Enviar POST /orders con la clave ya usada. 2. Consultar GET /orders. 3. Consultar GET /products/P01. 4. Consultar GET /cart
- **Datos de entrada:** Idempotency-Key=K-003, expectedTotal=236.00; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** HTTP 409; code IDEMPOTENCY_KEY_REUSED; mensaje "Esta solicitud ya se usó con otros datos. Genera una nueva."; el historial contiene solo O1; P01 sigue con stock 9; el carrito conserva P01 con quantity 2
- **Resultado obtenido:** … GET /products/P01 → 200; POST /cart/items → 200; POST /orders → 409 IDEMPOTENCY_KEY_REUSED; GET /orders → 200; GET /products/P01 → 200; GET /cart → 200. 8 de 8 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | IDEMPOTENCY_KEY_REUSED | IDEMPOTENCY_KEY_REUSED | Correcto |
| Respuesta: message | Esta solicitud ya se usó con otros datos. Genera una nueva. | Esta solicitud ya se usó con otros datos. Genera una nueva. | Correcto |
| Historial | 715ab12a-eb92-476f-8695-c973d325b18b | 715ab12a-eb92-476f-8695-c973d325b18b | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Carrito de A | P01×2 | P01×2 | Correcto |
