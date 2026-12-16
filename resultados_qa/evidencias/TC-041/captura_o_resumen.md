# TC-041: Dar envío gratuito con un neto de S/ 200.01

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-04
- **Riesgo:** Costo de envío (P1)
- **Tiempo:** 5 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P10 a S/ 200.01
- **Resultado esperado:** HTTP 200; subtotal 200.01; discount 0.00; igv 36.00; shipping 0.00; total 236.01
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 200.01 | 200.01 | Correcto |
| discount | 0.00 | 0.00 | Correcto |
| igv | 36.00 | 36.00 | Correcto |
| shipping | 0.00 | 0.00 | Correcto |
| total | 236.01 | 236.01 | Correcto |
