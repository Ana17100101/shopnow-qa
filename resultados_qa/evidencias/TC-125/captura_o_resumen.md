# TC-125: Cancelar el pedido al cumplirse el plazo máximo del pago

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-13; HU-03 / AC-22
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 10 ms
- **Pasos:** 1. Adelantar el reloj. 2. Ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01
- **Datos de entrada:** 30 min 0 s desde el inicio del pago (59 min 59 s desde la creación)
- **Resultado esperado:** status CANCELADO; P01 con stock 10
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Estado del pedido | CANCELADO | CANCELADO | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
