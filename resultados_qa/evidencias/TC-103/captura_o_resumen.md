# TC-103: Rechazar una dirección de 151 caracteres

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-16
- **Riesgo:** Longitud máxima de la dirección (P3)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar POST /orders. 2. Consultar GET /orders. 3. Consultar GET /products/P01
- **Datos de entrada:** expectedTotal=130.00; expectedPrices=P01:100.00; addressLine=letra "A" repetida 151 veces, district="Miraflores", phone="987654321"
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER; el historial sigue vacío; P01 sigue con stock 10
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 400 INVALID_PARAMETER; GET /orders → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
