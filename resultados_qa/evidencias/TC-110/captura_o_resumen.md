# TC-110: Usar la misma clave en el carrito y en el pedido

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-18
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Enviar POST /orders
- **Datos de entrada:** Idempotency-Key=K-008 en ambas; paso 1: productId=P01, quantity=1; paso 2: expectedTotal=130.00, expectedPrices=P01:100.00, shippingAddress=D1
- **Resultado esperado:** Paso 1: HTTP 200. Paso 2: HTTP 201; total 130.00
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 200 | 200 | Correcto |
| Paso 2: HTTP | 201 | 201 | Correcto |
| Total | 130.00 | 130.00 | Correcto |
