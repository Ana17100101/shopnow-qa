# TC-054: Crear el pedido al confirmar el importe actualizado

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-02
- **Riesgo:** Cambios de precio o descuento (P1)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar POST /orders con el total anterior. 2. Consultar GET /cart/summary. 3. Enviar POST /orders con el total nuevo y otra clave
- **Datos de entrada:** Paso 1: expectedTotal=130.00; expectedPrices=P01:100.00. Paso 3: expectedTotal=153.60; expectedPrices=P01:120.00; shippingAddress=D1 en ambos pasos
- **Resultado esperado:** Paso 1: HTTP 409, code PRICE_CHANGED. Paso 2: total 153.60. Paso 3: HTTP 201, total 153.60
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 409 PRICE_CHANGED; GET /cart/summary → 200; POST /orders → 201. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 409 | 409 | Correcto |
| Paso 1: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Paso 2: total | 153.60 | 153.60 | Correcto |
| Paso 3: HTTP | 201 | 201 | Correcto |
| Paso 3: total | 153.60 | 153.60 | Correcto |
