# TC-064: Consultar el detalle de un pedido propio

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-09
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /orders/{id de O1}
- **Datos de entrada:** id de O1; cliente ana.perez@dominio.com
- **Resultado esperado:** HTTP 200; id de O1; P01 con quantity 1; total "130.00"; status PENDIENTE
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 200 | 200 | Correcto |
| id | adc93470-c8f2-4c0d-b778-6bde28b0d3b6 | adc93470-c8f2-4c0d-b778-6bde28b0d3b6 | Correcto |
| Productos | P01×1 | P01×1 | Correcto |
| Total | 130.00 | 130.00 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
