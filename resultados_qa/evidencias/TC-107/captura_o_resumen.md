# TC-107: Reutilizar la clave con datos corregidos después de un rechazo

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-02; HU-03 / AC-17
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 32 ms
- **Pasos:** 1. Enviar POST /orders con el total anterior. 2. Enviar POST /orders con el total nuevo y la misma clave. 3. Consultar GET /orders
- **Datos de entrada:** Idempotency-Key=K-005 en ambos pasos. Paso 1: expectedTotal=130.00; expectedPrices=P01:100.00. Paso 2: expectedTotal=153.60; expectedPrices=P01:120.00; shippingAddress=D1 en ambos pasos
- **Resultado esperado:** Paso 1: HTTP 409, code PRICE_CHANGED. Paso 2: HTTP 201, total 153.60. Paso 3: hay exactamente 1 pedido
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 409 PRICE_CHANGED; POST /orders → 201; GET /orders → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 409 | 409 | Correcto |
| Paso 1: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Paso 2: HTTP | 201 | 201 | Correcto |
| Paso 2: total | 153.60 | 153.60 | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
