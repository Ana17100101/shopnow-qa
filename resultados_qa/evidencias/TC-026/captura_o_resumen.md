# TC-026: Rechazar una actualización superior al stock

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-03; HU-02A / AC-04
- **Riesgo:** Stock en el carrito (P2)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar PATCH /cart/items/P04. 2. Consultar GET /cart
- **Datos de entrada:** quantity=4
- **Resultado esperado:** HTTP 422; code INSUFFICIENT_STOCK; P04 conserva quantity 2
- **Resultado obtenido:** POST /cart/items → 200; PATCH /cart/items/P04 → 422 INSUFFICIENT_STOCK; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 422 | 422 | Correcto |
| Respuesta: code | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Carrito de A | P04×2 | P04×2 | Correcto |
