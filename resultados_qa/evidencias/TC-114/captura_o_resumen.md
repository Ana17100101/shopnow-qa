# TC-114: Permitir otro pedido cuando el anterior está confirmado

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-20
- **Riesgo:** Un solo pedido pendiente por cliente (P1)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar POST /orders
- **Datos de entrada:** expectedTotal=35.60; expectedPrices=P06:20.00; shippingAddress=D1
- **Resultado esperado:** HTTP 201; status PENDIENTE; total 35.60
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| Estado | PENDIENTE | PENDIENTE | Correcto |
| Total | 35.60 | 35.60 | Correcto |
