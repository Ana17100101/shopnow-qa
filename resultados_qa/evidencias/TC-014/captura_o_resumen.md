# TC-014: Rechazar agregar 6 unidades

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Límites de cantidad (P3)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=6
- **Resultado esperado:** HTTP 422; code MAX_QUANTITY_EXCEEDED; mensaje "Puedes comprar hasta 5 unidades del mismo producto."; el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 422 MAX_QUANTITY_EXCEEDED; GET /cart → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | MAX_QUANTITY_EXCEEDED | MAX_QUANTITY_EXCEEDED | Correcto |
| Respuesta: message | Puedes comprar hasta 5 unidades del mismo producto. | Puedes comprar hasta 5 unidades del mismo producto. | Correcto |
| Carrito de A | vacío | vacío | Correcto |
