# TC-064: Consultar el detalle de un pedido propio

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-09
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar GET /orders/{id de O1}
- **Datos de entrada:** id de O1; cliente ana.perez@dominio.com
- **Resultado esperado:** HTTP 200; id de O1; P01 con quantity 1; total "130.00"; status PENDIENTE
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 200. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 200 | 200 | Correcto |
| id | c2d80fe2-8ba8-4d17-90a7-2bbf30ad1450 | c2d80fe2-8ba8-4d17-90a7-2bbf30ad1450 | Correcto |
| Productos | P01×1 | P01×1 | Correcto |
| Total | 130.00 | 130.00 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
