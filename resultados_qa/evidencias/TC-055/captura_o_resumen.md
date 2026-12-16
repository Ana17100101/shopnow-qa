# TC-055: Crear un pedido con todo el stock disponible

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-03
- **Riesgo:** Stock y transacción al crear el pedido (P1)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /products/P04
- **Datos de entrada:** expectedTotal=189.00; expectedPrices=P04:50.00; shippingAddress=D1
- **Resultado esperado:** HTTP 201; status PENDIENTE; P04 queda con stock 0 y availability AGOTADO
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P04 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
| Stock de P04 | 0 | 0 | Correcto |
| Disponibilidad de P04 | AGOTADO | AGOTADO | Correcto |
