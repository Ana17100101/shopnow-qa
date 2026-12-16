# TC-004: Recorrer todas las páginas sin repetir ni omitir productos

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02
- **Riesgo:** Páginas, filtro y detalle del catálogo (P3)
- **Tiempo:** 12 ms
- **Pasos:** 1. Consultar la página 1. 2. Consultar la página 2. 3. Consultar la página 3
- **Datos de entrada:** page=1, page=2 y page=3
- **Resultado esperado:** HTTP 200 en las tres; 5, 5 y 2 productos; los 12 aparecen una sola vez
- **Resultado obtenido:** GET /products?page=1 → 200; GET /products?page=2 → 200; GET /products?page=3 → 200. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Página 1: HTTP | 200 | 200 | Correcto |
| Productos de la página 1 | 5 | 5 | Correcto |
| Página 2: HTTP | 200 | 200 | Correcto |
| Productos de la página 2 | 5 | 5 | Correcto |
| Página 3: HTTP | 200 | 200 | Correcto |
| Productos de la página 3 | 2 | 2 | Correcto |
| Los 12 aparecen una sola vez | P01, P02, P03, P04, P05, P06, P07, P08, P09, P10, P11, P12 | P01, P02, P03, P04, P05, P06, P07, P08, P09, P10, P11, P12 | Correcto |
