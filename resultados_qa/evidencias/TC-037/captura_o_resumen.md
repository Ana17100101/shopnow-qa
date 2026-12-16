# TC-037: Limitar al 30% un descuento mayor

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-03
- **Riesgo:** Descuentos y desglose del importe (P1)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P15 a S/ 100.00 con 31%
- **Resultado esperado:** HTTP 200; subtotal 100.00; discount 30.00; igv 12.60; shipping 12.00; total 94.60
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 100.00 | 100.00 | Correcto |
| discount | 30.00 | 30.00 | Correcto |
| igv | 12.60 | 12.60 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 94.60 | 94.60 | Correcto |
