# TC-113: Permitir otro pedido después de que vence el anterior

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-12; HU-03 / AC-20
- **Riesgo:** Un solo pedido pendiente por cliente (P1)
- **Tiempo:** 16 ms
- **Pasos:** 1. Adelantar el reloj. 2. Consultar O1. 3. Enviar POST /orders
- **Datos de entrada:** 30 min 0 s desde la creación de O1; expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1
- **Resultado esperado:** Paso 2: status CANCELADO. Paso 3: HTTP 201; status PENDIENTE; total 35.60
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; POST /cart/items → 200; GET /orders/{id} → 200; POST /orders → 201. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Estado de O1 | CANCELADO | CANCELADO | Correcto |
| Respuesta: HTTP | 201 | 201 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
| Total | 35.60 | 35.60 | Correcto |
