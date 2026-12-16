# TC-013: Rechazar agregar 0 unidades

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Límites de cantidad (P3)
- **Tiempo:** 6 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=0
- **Resultado esperado:** HTTP 422; code INVALID_QUANTITY; mensaje "La cantidad debe ser mayor que cero."; el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 422 INVALID_QUANTITY; GET /cart → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | INVALID_QUANTITY | INVALID_QUANTITY | Correcto |
| Respuesta: message | La cantidad debe ser mayor que cero. | La cantidad debe ser mayor que cero. | Correcto |
| Carrito de A | vacío | vacío | Correcto |
