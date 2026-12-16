# TC-020: Rechazar un producto inexistente

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Casos poco frecuentes del carrito (P3)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P99999999, quantity=1
- **Resultado esperado:** HTTP 404; code PRODUCT_NOT_FOUND; el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 404 PRODUCT_NOT_FOUND; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 404 | 404 | Correcto |
| Respuesta: code | PRODUCT_NOT_FOUND | PRODUCT_NOT_FOUND | Correcto |
| Carrito de A | vacío | vacío | Correcto |
