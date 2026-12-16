# TC-011: Agregar la cantidad mínima

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-01; HU-02A / AC-02
- **Riesgo:** Operaciones básicas del carrito (P2)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=1
- **Resultado esperado:** HTTP 200; el carrito contiene P01 con quantity 1 y unitPrice "100.00"
- **Resultado obtenido:** POST /cart/items → 200; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito | P01×1 | P01×1 | Correcto |
| unitPrice | 100.00 | 100.00 | Correcto |
