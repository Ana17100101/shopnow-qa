# TC-021: Rechazar una cantidad decimal

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-04
- **Riesgo:** Límites de cantidad (P3)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=1.5
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER; el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 400 INVALID_PARAMETER; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Carrito de A | vacío | vacío | Correcto |
