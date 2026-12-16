# TC-121: Confirmar un pedido cuyo pago se aprueba después de los 30 minutos

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-11; HU-03 / AC-22
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 14 ms
- **Pasos:** 1. Adelantar el reloj. 2. Aprobar el pago. 3. Ejecutar el proceso de vencimiento. 4. Consultar el pedido. 5. Consultar GET /products/P01
- **Datos de entrada:** Pago aprobado a los 31 min
- **Resultado esperado:** status CONFIRMADO; P01 con stock 8
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Estado del pedido | CONFIRMADO | CONFIRMADO | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
