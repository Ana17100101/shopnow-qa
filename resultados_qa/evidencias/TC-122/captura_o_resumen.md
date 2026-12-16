# TC-122: Cancelar un pedido cuyo pago se rechaza después de los 30 minutos

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-13; HU-03 / AC-22
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 25 ms
- **Pasos:** 1. Adelantar el reloj. 2. Rechazar el pago. 3. Consultar el pedido. 4. Consultar GET /products/P01
- **Datos de entrada:** Pago rechazado a los 31 min
- **Resultado esperado:** status CANCELADO; P01 con stock 10
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Estado del pedido | CANCELADO | CANCELADO | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
