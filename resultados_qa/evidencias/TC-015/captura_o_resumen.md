# TC-015: Agregar una cantidad igual al stock

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-02
- **Riesgo:** Stock en el carrito (P2)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P04, quantity=3
- **Resultado esperado:** HTTP 200; el carrito contiene P04 con quantity 3
- **Resultado obtenido:** POST /cart/items → 200; GET /cart → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito de A | P04×3 | P04×3 | Correcto |
