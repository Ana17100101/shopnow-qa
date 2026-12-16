# TC-079: Consultar una página posterior a la última

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-05
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=3
- **Resultado esperado:** HTTP 200; items es []; totalPages 2
- **Resultado obtenido:** GET /orders?page=3 → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| items | [] | [] | Correcto |
| totalPages | 2 | 2 | Correcto |
