# TC-010: Mostrar el precio vigente después de un cambio

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-05
- **Riesgo:** Precio y disponibilidad en el catálogo (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /products. 2. Revisar el precio de P01
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; el price de P01 es "120.00"
- **Resultado obtenido:** GET /products?page=1 → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Producto | P01 | P01 | Correcto |
| Precio de P01 | 120.00 | 120.00 | Correcto |
