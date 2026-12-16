# TC-071: No cancelar un pedido confirmado

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-11
- **Riesgo:** Vencimiento a los 30 minutos (P1)
- **Tiempo:** 17 ms
- **Pasos:** 1. Adelantar el reloj. 2. Ejecutar el proceso de vencimiento. 3. Consultar el pedido. 4. Consultar GET /products/P01
- **Datos de entrada:** 30 min 1 s desde la creación
- **Resultado esperado:** status CONFIRMADO; P01 con stock 8
- **Resultado obtenido:** GET /orders/{id} → 200; GET /products/P01 → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Estado del pedido | CONFIRMADO | CONFIRMADO | Correcto |
| Stock de P01 | 8 | 8 | Correcto |
