# TC-106: Permitir que el redondeo supere el tope por menos de un céntimo

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-03; HU-02B / AC-10
- **Riesgo:** Descuentos y desglose del importe (P1)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P22 a S/ 33.35; 30% del subtotal sin redondear 10.005
- **Resultado esperado:** HTTP 200; subtotal 33.35; discount 10.01; igv 4.20; shipping 12.00; total 39.54
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 33.35 | 33.35 | Correcto |
| discount | 10.01 | 10.01 | Correcto |
| igv | 4.20 | 4.20 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 39.54 | 39.54 | Correcto |
