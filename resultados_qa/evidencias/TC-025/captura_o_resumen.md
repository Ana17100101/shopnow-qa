# TC-025: Rechazar una actualización a 6

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-03; HU-02A / AC-04
- **Riesgo:** Límites de cantidad (P3)
- **Tiempo:** 6 ms
- **Pasos:** 1. Enviar PATCH /cart/items/P01. 2. Consultar GET /cart
- **Datos de entrada:** quantity=6
- **Resultado esperado:** HTTP 422; code MAX_QUANTITY_EXCEEDED; P01 conserva quantity 2
- **Resultado obtenido:** POST /cart/items → 200; PATCH /cart/items/P01 → 422 MAX_QUANTITY_EXCEEDED; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | MAX_QUANTITY_EXCEEDED | MAX_QUANTITY_EXCEEDED | Correcto |
| Carrito de A | P01×2 | P01×2 | Correcto |
