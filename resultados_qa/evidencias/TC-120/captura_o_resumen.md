# TC-120: No cancelar un pedido con un pago iniciado a tiempo

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-12; HU-03 / AC-22
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 16 ms
- **Pasos:** 1. Adelantar el reloj e iniciar el pago. 2. Adelantar el reloj y ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01
- **Datos de entrada:** Pago iniciado a los 29 min 59 s; vencimiento ejecutado a los 30 min 1 s; pago sin resultado
- **Resultado esperado:** status PENDIENTE; P01 con stock 8
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Estado del pedido | PENDIENTE | PENDIENTE | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
