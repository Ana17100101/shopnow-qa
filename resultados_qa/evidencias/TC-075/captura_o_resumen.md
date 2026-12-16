# TC-075: Verificar los datos de cada pedido

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-03
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; O1 muestra su id, createdAt equivalente a 2026-12-10T10:30:00-05:00, amounts.total "130.00" y status PENDIENTE
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders?page=1 → 200. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 200 | 200 | Correcto |
| id | 8e0bd2b6-8f3b-4f77-a855-50332af95236 | 8e0bd2b6-8f3b-4f77-a855-50332af95236 | Correcto |
| createdAt | 12/10/2026 15:30:00 | 12/10/2026 15:30:00 | Correcto |
| Total | 130.00 | 130.00 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
