# TC-009: Mostrar como disponible un producto con 1 unidad

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-04
- **Riesgo:** Precio y disponibilidad en el catálogo (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; P21 tiene stock 1 y availability DISPONIBLE
- **Resultado obtenido:** GET /products?page=1 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Producto | P21 | P21 | Correcto |
| Stock de P21 | 1 | 1 | Correcto |
| Disponibilidad de P21 | DISPONIBLE | DISPONIBLE | Correcto |
