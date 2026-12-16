# TC-017: Rechazar un producto agotado

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Stock en el carrito (P2)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P02, quantity=1
- **Resultado esperado:** HTTP 422; code INSUFFICIENT_STOCK; el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 422 INSUFFICIENT_STOCK; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Carrito de A | vacío | vacío | Correcto |
