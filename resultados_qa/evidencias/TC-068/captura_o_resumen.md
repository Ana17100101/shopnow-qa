# TC-068: Mantener pendiente un pedido antes del vencimiento

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-12
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 14 ms
- **Pasos:** 1. Adelantar el reloj. 2. Consultar el pedido. 3. Consultar GET /products/P01
- **Datos de entrada:** 29 min 59 s desde la creación
- **Resultado esperado:** status PENDIENTE; P01 con stock 8
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Estado del pedido | PENDIENTE | PENDIENTE | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
