# TC-119: Aceptar un distrito de Lima con tildes

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-16; HU-03 / AC-21
- **Riesgo:** Dirección y teléfono válidos (P2)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar POST /orders. 2. Enviar GET /orders/{id del pedido creado}
- **Datos de entrada:** expectedTotal=130.00; expectedPrices=P01:100.00; addressLine="Av. Larco 123", district="Jesús María", phone="987654321"
- **Resultado esperado:** Paso 1: HTTP 201. Paso 2: HTTP 200; district "Jesús María"
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 201 | 201 | Correcto |
| Paso 2: HTTP | 200 | 200 | Correcto |
| addressLine | Av. Larco 123 | Av. Larco 123 | Correcto |
| district | Jesús María | Jesús María | Correcto |
| phone | 987654321 | 987654321 | Correcto |
