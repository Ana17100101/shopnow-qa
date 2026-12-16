# TC-003: Pasar a una segunda página con 6 productos

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02
- **Riesgo:** Páginas, filtro y detalle del catálogo (P3)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /products con page=1. 2. Enviar GET /products con page=2
- **Datos de entrada:** page=1 y page=2
- **Resultado esperado:** Ambas HTTP 200; la página 1 muestra P01 a P05 y la 2 solo P06; totalPages 2
- **Resultado obtenido:** GET /products?page=1 → 200; GET /products?page=2 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Página 1: HTTP | 200 | 200 | Correcto |
| Página 2: HTTP | 200 | 200 | Correcto |
| Página 1 | P01, P02, P03, P04, P05 | P01, P02, P03, P04, P05 | Correcto |
| Página 2 | P06 | P06 | Correcto |
| totalPages | 2 | 2 | Correcto |
