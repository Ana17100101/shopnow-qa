# TC-108: Reutilizar la clave después de un error interno

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-07; HU-03 / AC-17
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 26 ms
- **Pasos:** 1. Enviar POST /orders. 2. Retirar el fallo. 3. Repetir la misma solicitud. 4. Consultar GET /orders y GET /products/P01
- **Datos de entrada:** Idempotency-Key=K-006, expectedTotal=236.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Paso 1: HTTP 500, code INTERNAL_ERROR. Paso 3: HTTP 201. Paso 4: hay exactamente 1 pedido y P01 queda con stock 8
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 500 INTERNAL_ERROR; POST /orders → 201; GET /orders → 200; GET /products/P01 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 500 | 500 | Correcto |
| Paso 1: code | INTERNAL_ERROR | INTERNAL_ERROR | Correcto |
| Paso 3: HTTP | 201 | 201 | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
