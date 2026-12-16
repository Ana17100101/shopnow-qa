# TC-050: Evaluar el mínimo antes del descuento

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-02
- **Riesgo:** Condiciones para crear el pedido (P2)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar POST /orders
- **Datos de entrada:** expectedTotal=28.52; expectedPrices=P12:20.00; shippingAddress=D1
- **Resultado esperado:** HTTP 201; status PENDIENTE; subtotal 20.00; discount 6.00; igv 2.52; shipping 12.00; total 28.52
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
| subtotal | 20.00 | 20.00 | Correcto |
| discount | 6.00 | 6.00 | Correcto |
| igv | 2.52 | 2.52 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 28.52 | 28.52 | Correcto |
