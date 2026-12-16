# TC-093: Avisar cuando cambia el descuento y no el precio

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-02
- **Riesgo:** Cambios de precio o descuento (P1)
- **Tiempo:** 14 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /orders
- **Datos de entrada:** expectedTotal=54.48; expectedPrices=P03:40.00; shippingAddress=D1
- **Resultado esperado:** HTTP 409; code PRICE_CHANGED; la respuesta incluye P03 con unitPrice "40.00" y amounts.total "59.20"; no se crea el pedido
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200; POST /orders → 409 PRICE_CHANGED; GET /orders → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: total visto | 54.48 | 54.48 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Precios vigentes | P03:40.00 | P03:40.00 | Correcto |
| Total actualizado | 59.20 | 59.20 | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
