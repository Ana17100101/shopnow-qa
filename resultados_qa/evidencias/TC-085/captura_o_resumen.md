# TC-085: Filtrar por una categoría sin productos

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-06
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** category=juguetes, page=1
- **Resultado esperado:** HTTP 200; items es []; totalItems 0; totalPages 0
- **Resultado obtenido:** GET /products?category=juguetes&page=1 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| items | [] | [] | Correcto |
| totalItems | 0 | 0 | Correcto |
| totalPages | 0 | 0 | Correcto |
