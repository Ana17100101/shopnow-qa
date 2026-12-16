# TC-051: Avisar cuando el precio sube

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-08; HU-03 / AC-02
- **Riesgo:** Cambios de precio o descuento (P1)
- **Tiempo:** 14 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /cart. 4. Consultar GET /cart/summary
- **Datos de entrada:** expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** HTTP 409; code PRICE_CHANGED; no se crea el pedido; el carrito conserva P01 con quantity 1; la respuesta incluye P01 con unitPrice "120.00" y amounts.total "153.60", igual que GET /cart/summary; el stock de P01 sigue en 10
- **Resultado obtenido:** … GET /cart/summary → 200; POST /orders → 409 PRICE_CHANGED; GET /cart/summary → 200; GET /orders → 200; GET /cart → 200; GET /products/P01 → 200. 9 de 9 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: total visto | 130.00 | 130.00 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Precios vigentes | P01:120.00 | P01:120.00 | Correcto |
| Total actualizado | 153.60 | 153.60 | Correcto |
| Total de GET /cart/summary | 153.60 | 153.60 | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
| Carrito de A | P01×1 | P01×1 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
