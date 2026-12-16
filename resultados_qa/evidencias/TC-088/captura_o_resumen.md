# TC-088: Consultar el detalle de un producto agotado y sin descuento

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-07
- **Riesgo:** Páginas, filtro y detalle del catálogo (P3)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar GET /products/P02
- **Datos de entrada:** productId=P02
- **Resultado esperado:** HTTP 200; id P02, price "80.00", stock 0 y availability AGOTADO; currentDiscount es null
- **Resultado obtenido:** GET /products/P02 → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| id | P02 | P02 | Correcto |
| price | 80.00 | 80.00 | Correcto |
| stock | 0 | 0 | Correcto |
| availability | AGOTADO | AGOTADO | Correcto |
| currentDiscount está presente y es null | se cumple | se cumple | Correcto |
