# TC-060: Devolver el pedido original en un reintento

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-05; HU-03 / AC-06
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 127 ms
- **Pasos:** 1. Enviar POST /orders. 2. Repetir la misma solicitud. 3. Consultar GET /orders. 4. Consultar GET /products/P01
- **Datos de entrada:** Idempotency-Key=K-001, expectedTotal=130.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Paso 1: HTTP 201. Paso 2: HTTP 200 con el mismo id. El historial tiene 1 pedido; P01 queda con stock 9
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; POST /orders → 200; GET /orders → 200; GET /products/P01 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 201 | 201 | Correcto |
| Paso 2: HTTP | 200 | 200 | Correcto |
| Mismo id | 0af30276-f67a-4886-9948-a97dc2cc13a6 | 0af30276-f67a-4886-9948-a97dc2cc13a6 | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
