# TC-005: Consultar una página posterior a la última

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** page=4
- **Resultado esperado:** HTTP 200; items es []; totalPages 3
- **Resultado obtenido:** GET /products?page=4 → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| items | [] | [] | Correcto |
| totalPages | 3 | 3 | Correcto |
