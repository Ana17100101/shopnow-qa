# TC-102: Aceptar una dirección de 150 caracteres

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-16
- **Riesgo:** Longitud máxima de la dirección (P3)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar POST /orders
- **Datos de entrada:** expectedTotal=130.00; expectedPrices=P01:100.00; addressLine=letra "A" repetida 150 veces, district="Miraflores", phone="987654321"
- **Resultado esperado:** HTTP 201; el pedido guarda los 150 caracteres
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 201 | 201 | Correcto |
| Paso 2: HTTP | 200 | 200 | Correcto |
| addressLine | AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA | AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA | Correcto |
| district | Miraflores | Miraflores | Correcto |
| phone | 987654321 | 987654321 | Correcto |
