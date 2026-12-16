# TC-042: Cobrar envío si el descuento baja el neto de S/ 200.00

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-04
- **Riesgo:** Costo de envío (P1)
- **Tiempo:** 6 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P11 a S/ 200.00 con 10%
- **Resultado esperado:** HTTP 200; subtotal 200.00; discount 20.00; igv 32.40; shipping 12.00; total 224.40
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 200.00 | 200.00 | Correcto |
| discount | 20.00 | 20.00 | Correcto |
| igv | 32.40 | 32.40 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 224.40 | 224.40 | Correcto |
