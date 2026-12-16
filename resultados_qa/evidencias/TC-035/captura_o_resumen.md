# TC-035: Aplicar un descuento menor que el tope

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-03
- **Riesgo:** Descuentos y desglose del importe (P1)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P13 a S/ 100.00 con 29%
- **Resultado esperado:** HTTP 200; subtotal 100.00; discount 29.00; igv 12.78; shipping 12.00; total 95.78
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 100.00 | 100.00 | Correcto |
| discount | 29.00 | 29.00 | Correcto |
| igv | 12.78 | 12.78 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 95.78 | 95.78 | Correcto |
