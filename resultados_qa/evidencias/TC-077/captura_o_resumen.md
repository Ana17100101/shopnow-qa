# TC-077: Mostrar una sola página con 5 pedidos

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-05
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; 5 pedidos; totalItems 5; totalPages 1
- **Resultado obtenido:** GET /orders?page=1 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Pedidos mostrados | 5 | 5 | Correcto |
| totalItems | 5 | 5 | Correcto |
| totalPages | 1 | 1 | Correcto |
