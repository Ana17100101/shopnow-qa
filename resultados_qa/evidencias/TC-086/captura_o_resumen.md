# TC-086: Paginar los resultados de un filtro

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02; HU-01 / AC-06
- **Riesgo:** Páginas, filtro y detalle del catálogo (P3)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /products con page=1. 2. Enviar GET /products con page=2
- **Datos de entrada:** category=general, page=1 y page=2
- **Resultado esperado:** HTTP 200 en ambas; la página 1 muestra P01, P04, P05, P06 y P07, y la 2 solo P12; totalItems 6; totalPages 2
- **Resultado obtenido:** GET /products?category=general&page=1 → 200; GET /products?category=general&page=2 → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Página 1: HTTP | 200 | 200 | Correcto |
| Página 2: HTTP | 200 | 200 | Correcto |
| Página 1 | P01, P04, P05, P06, P07 | P01, P04, P05, P06, P07 | Correcto |
| Página 2 | P12 | P12 | Correcto |
| totalItems | 6 | 6 | Correcto |
| totalPages | 2 | 2 | Correcto |
