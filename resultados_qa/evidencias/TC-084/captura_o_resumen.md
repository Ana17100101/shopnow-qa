# TC-084: Filtrar los productos de una categoría

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-06
- **Riesgo:** Páginas, filtro y detalle del catálogo (P3)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** category=accesorios, page=1
- **Resultado esperado:** HTTP 200; items contiene exactamente P02 y P03; P02 aparece como AGOTADO; totalItems 2
- **Resultado obtenido:** GET /products?category=accesorios&page=1 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Productos | P02, P03 | P02, P03 | Correcto |
| Disponibilidad de P02 | AGOTADO | AGOTADO | Correcto |
| totalItems | 2 | 2 | Correcto |
