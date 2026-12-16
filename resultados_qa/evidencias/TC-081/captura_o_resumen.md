# TC-081: Mostrar una lista vacía sin pedidos

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-06
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; items es []; totalItems 0; totalPages 0
- **Resultado obtenido:** GET /orders?page=1 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| items | [] | [] | Correcto |
| totalItems | 0 | 0 | Correcto |
| totalPages | 0 | 0 | Correcto |
