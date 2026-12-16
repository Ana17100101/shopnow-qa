# TC-016: Rechazar una cantidad superior al stock

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Stock en el carrito (P2)
- **Tiempo:** 6 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P04, quantity=4
- **Resultado esperado:** HTTP 422; code INSUFFICIENT_STOCK; mensaje "No hay stock suficiente."; el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 422 INSUFFICIENT_STOCK; GET /cart → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Respuesta: message | No hay stock suficiente. | No hay stock suficiente. | Correcto |
| Carrito de A | vacío | vacío | Correcto |
