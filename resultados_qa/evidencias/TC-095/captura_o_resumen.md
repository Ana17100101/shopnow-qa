# TC-095: Guardar la dirección de envío en el pedido

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-16
- **Riesgo:** Registro completo del pedido (P1)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /orders. 2. Enviar GET /orders/{id del pedido creado}
- **Datos de entrada:** expectedTotal=130.00; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Paso 1: HTTP 201. Paso 2: HTTP 200; shippingAddress con addressLine "Av. Larco 123", district "Miraflores" y phone "987654321"
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 201 | 201 | Correcto |
| Paso 2: HTTP | 200 | 200 | Correcto |
| addressLine | Av. Larco 123 | Av. Larco 123 | Correcto |
| district | Miraflores | Miraflores | Correcto |
| phone | 987654321 | 987654321 | Correcto |
