# TC-058: Crear un pedido con sus datos completos

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-04
- **Riesgo:** Registro completo del pedido (P1)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /orders
- **Datos de entrada:** expectedTotal=278.48; expectedPrices=P01:100.00, P03:40.00; shippingAddress=D1
- **Resultado esperado:** HTTP 201; id con formato UUID; status PENDIENTE; items P01 con quantity 2 y P03 con quantity 1; subtotal 240.00; discount 4.00; igv 42.48; shipping 0.00; total 278.48
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; POST /orders → 201. 9 de 9 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| El id es un UUID | se cumple | se cumple | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
| Productos | P01×2, P03×1 | P01×2, P03×1 | Correcto |
| subtotal | 240.00 | 240.00 | Correcto |
| discount | 4.00 | 4.00 | Correcto |
| igv | 42.48 | 42.48 | Correcto |
| shipping | 0.00 | 0.00 | Correcto |
| total | 278.48 | 278.48 | Correcto |
