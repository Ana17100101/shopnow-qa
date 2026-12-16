# TC-039: Cobrar envío con un neto de S/ 199.99

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-04
- **Riesgo:** Costo de envío (P1)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P08 a S/ 199.99
- **Resultado esperado:** HTTP 200; subtotal 199.99; discount 0.00; igv 36.00; shipping 12.00; total 247.99
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 199.99 | 199.99 | Correcto |
| discount | 0.00 | 0.00 | Correcto |
| igv | 36.00 | 36.00 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 247.99 | 247.99 | Correcto |
