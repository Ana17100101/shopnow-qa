# TC-049: Aceptar un subtotal de S/ 20.01

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-02; HU-03 / AC-01
- **Riesgo:** Condiciones para crear el pedido (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /orders
- **Datos de entrada:** expectedTotal=35.61; expectedPrices=P07:20.01; shippingAddress=D1
- **Resultado esperado:** HTTP 201; status PENDIENTE; subtotal 20.01; discount 0.00; igv 3.60; shipping 12.00; total 35.61
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
| subtotal | 20.01 | 20.01 | Correcto |
| discount | 0.00 | 0.00 | Correcto |
| igv | 3.60 | 3.60 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 35.61 | 35.61 | Correcto |
