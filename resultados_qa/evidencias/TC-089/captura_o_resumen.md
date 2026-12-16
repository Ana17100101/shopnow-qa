# TC-089: Consultar un producto inexistente

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-08
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 4 ms
- **Pasos:** 1. Enviar GET /products/P99999999
- **Datos de entrada:** productId=P99999999
- **Resultado esperado:** HTTP 404; code PRODUCT_NOT_FOUND; mensaje "El producto no fue encontrado."
- **Resultado obtenido:** GET /products/P99999999 → 404 PRODUCT_NOT_FOUND. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 404 | 404 | Correcto |
| Respuesta: code | PRODUCT_NOT_FOUND | PRODUCT_NOT_FOUND | Correcto |
| Respuesta: message | El producto no fue encontrado. | El producto no fue encontrado. | Correcto |
