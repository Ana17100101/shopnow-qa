# TC-069: Cancelar un pedido al cumplir 30 minutos

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-11; HU-03 / AC-12
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 12 ms
- **Pasos:** 1. Adelantar el reloj. 2. Consultar el pedido. 3. Consultar GET /products/P01
- **Datos de entrada:** 30 min 0 s desde la creación
- **Resultado esperado:** status CANCELADO; P01 con stock 10
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
| Estado del pedido | CANCELADO | CANCELADO | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
