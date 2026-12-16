# TC-092: Detectar cambios de precio que no alteran el total

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-08; HU-03 / AC-02
- **Riesgo:** Cambios de precio o descuento (P1)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /cart
- **Datos de entrada:** expectedTotal=354.00; expectedPrices=P01:100.00, P09:200.00; shippingAddress=D1
- **Resultado esperado:** HTTP 409; code PRICE_CHANGED; la respuesta incluye P01 con unitPrice "110.00", P09 con unitPrice "190.00" y amounts.total "354.00"; no se crea el pedido; el carrito conserva ambos productos
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart/summary → 200; POST /orders → 409 PRICE_CHANGED; GET /orders → 200; GET /cart → 200. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: total visto | 354.00 | 354.00 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Precios vigentes | P01:110.00, P09:190.00 | P01:110.00, P09:190.00 | Correcto |
| Total actualizado | 354.00 | 354.00 | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
| Carrito de A | P01×1, P09×1 | P01×1, P09×1 | Correcto |
