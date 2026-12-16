# TC-045: Redondear el descuento total una sola vez

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-07
- **Riesgo:** Redondeo (P1)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P17 y P18 a S/ 10.05 con 10%
- **Resultado esperado:** HTTP 200; subtotal 20.10; discount 2.01; igv 3.26; shipping 12.00; total 33.35; el descuento no es 2.02
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 20.10 | 20.10 | Correcto |
| discount | 2.01 | 2.01 | Correcto |
| igv | 3.26 | 3.26 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 33.35 | 33.35 | Correcto |
