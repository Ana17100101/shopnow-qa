# TC-012: Agregar la cantidad máxima

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-02
- **Riesgo:** Operaciones básicas del carrito (P2)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=5
- **Resultado esperado:** HTTP 200; el carrito contiene P01 con quantity 5
- **Resultado obtenido:** POST /cart/items → 200; GET /cart → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito de A | P01×5 | P01×5 | Correcto |
