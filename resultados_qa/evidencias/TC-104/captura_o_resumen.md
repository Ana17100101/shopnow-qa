# TC-104: Rechazar la misma clave con otra dirección

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-15
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar POST /orders con la clave ya usada. 2. Consultar GET /orders. 3. Consultar el detalle de O1
- **Datos de entrada:** Idempotency-Key=K-004, expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D2
- **Resultado esperado:** HTTP 409; code IDEMPOTENCY_KEY_REUSED; el historial contiene solo O1; O1 conserva la dirección D1
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; POST /orders → 409 IDEMPOTENCY_KEY_REUSED; GET /orders → 200; GET /orders/{id} → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | IDEMPOTENCY_KEY_REUSED | IDEMPOTENCY_KEY_REUSED | Correcto |
| Historial | 870f6997-49ae-4fcd-8adb-c14a06078b51 | 870f6997-49ae-4fcd-8adb-c14a06078b51 | Correcto |
| Dirección de O1 | Av. Larco 123, Miraflores, 987654321 | Av. Larco 123, Miraflores, 987654321 | Correcto |
