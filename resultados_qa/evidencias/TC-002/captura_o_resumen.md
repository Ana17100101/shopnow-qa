# TC-002: Mostrar una sola página con 5 productos

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02
- **Riesgo:** Páginas, filtro y detalle del catálogo (P3)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; 5 productos; totalItems 5; totalPages 1
- **Resultado obtenido:** GET /products?page=1 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Productos mostrados | 5 | 5 | Correcto |
| totalItems | 5 | 5 | Correcto |
| totalPages | 1 | 1 | Correcto |
