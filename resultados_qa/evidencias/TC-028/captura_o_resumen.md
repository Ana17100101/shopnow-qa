# TC-028: Rechazar la eliminación de un producto que no está en el carrito

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-05
- **Riesgo:** Casos poco frecuentes del carrito (P3)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar DELETE /cart/items/P01. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01
- **Resultado esperado:** HTTP 404; code CART_ITEM_NOT_FOUND; P03 conserva quantity 1
- **Resultado obtenido:** POST /cart/items → 200; DELETE /cart/items/P01 → 404 CART_ITEM_NOT_FOUND; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 404 | 404 | Correcto |
| Respuesta: code | CART_ITEM_NOT_FOUND | CART_ITEM_NOT_FOUND | Correcto |
| Carrito de A | P03×1 | P03×1 | Correcto |
