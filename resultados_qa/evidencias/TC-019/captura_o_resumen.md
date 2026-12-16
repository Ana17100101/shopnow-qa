# TC-019: Rechazar una suma que supera 5 unidades

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Límites de cantidad (P3)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=3
- **Resultado esperado:** HTTP 422; code MAX_QUANTITY_EXCEEDED; P01 conserva quantity 3
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 422 MAX_QUANTITY_EXCEEDED; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | MAX_QUANTITY_EXCEEDED | MAX_QUANTITY_EXCEEDED | Correcto |
| Carrito de A | P01×3 | P01×3 | Correcto |
