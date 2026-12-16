# TC-111: Informar primero el cambio de precio cuando también falta stock

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-02; HU-03 / AC-03; HU-03 / AC-19
- **Riesgo:** Cambios de precio o descuento (P1)
- **Tiempo:** 16 ms
- **Pasos:** 1. Enviar POST /orders con el total anterior. 2. Enviar POST /orders con el total nuevo. 3. Consultar GET /orders
- **Datos de entrada:** Paso 1: expectedTotal=189.00; expectedPrices=P04:50.00. Paso 2: expectedTotal=224.40; expectedPrices=P04:60.00; shippingAddress=D1 en ambos pasos
- **Resultado esperado:** Paso 1: HTTP 409, code PRICE_CHANGED, P04 con unitPrice "60.00" y amounts.total "224.40". Paso 2: HTTP 409, code INSUFFICIENT_STOCK. Paso 3: no hay pedidos
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200; POST /orders → 409 PRICE_CHANGED; POST /orders → 409 INSUFFICIENT_STOCK; GET /orders → 200. 8 de 8 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: total visto | 189.00 | 189.00 | Correcto |
| Paso 1: HTTP | 409 | 409 | Correcto |
| Paso 1: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Paso 1: precios vigentes | P04:60.00 | P04:60.00 | Correcto |
| Paso 1: total actualizado | 224.40 | 224.40 | Correcto |
| Paso 2: HTTP | 409 | 409 | Correcto |
| Paso 2: code | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
