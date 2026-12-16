# TC-046: Redondear el IGV total una sola vez

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-07
- **Riesgo:** Redondeo (P1)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P19 y P20 a S/ 10.14
- **Resultado esperado:** HTTP 200; subtotal 20.28; discount 0.00; igv 3.65; shipping 12.00; total 35.93; el IGV no es 3.66
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 20.28 | 20.28 | Correcto |
| discount | 0.00 | 0.00 | Correcto |
| igv | 3.65 | 3.65 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 35.93 | 35.93 | Correcto |
