# TC-033: Calcular el desglose con varios productos

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-01; HU-02B / AC-06
- **Riesgo:** Descuentos y desglose del importe (P1)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P01 a S/ 100.00; P03 a S/ 40.00 con 10%
- **Resultado esperado:** HTTP 200; subtotal 240.00; discount 4.00; igv 42.48; shipping 0.00; total 278.48
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 240.00 | 240.00 | Correcto |
| discount | 4.00 | 4.00 | Correcto |
| igv | 42.48 | 42.48 | Correcto |
| shipping | 0.00 | 0.00 | Correcto |
| total | 278.48 | 278.48 | Correcto |
