# TC-091: Impedir que un cliente cambie la cantidad en el carrito de otro

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-06
- **Riesgo:** Acceso a datos de otro cliente (P1)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar PATCH /cart/items/P01 con la credencial de B. 2. Consultar GET /cart con la credencial de A
- **Datos de entrada:** productId=P01, quantity=5, cliente luis.rojas@dominio.com
- **Resultado esperado:** HTTP 404; code CART_ITEM_NOT_FOUND; el carrito de A conserva P01 con quantity 2
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; PATCH /cart/items/P01 → 404 CART_ITEM_NOT_FOUND; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 404 | 404 | Correcto |
| Respuesta: code | CART_ITEM_NOT_FOUND | CART_ITEM_NOT_FOUND | Correcto |
| Carrito de A | P01×2 | P01×2 | Correcto |
