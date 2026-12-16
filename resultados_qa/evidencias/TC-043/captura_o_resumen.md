# TC-043: Redondear hacia arriba el medio céntimo del IGV

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-05; HU-02B / AC-07
- **Riesgo:** Redondeo (P1)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P16 a S/ 20.25; IGV sin redondear 3.645
- **Resultado esperado:** HTTP 200; subtotal 20.25; discount 0.00; igv 3.65; shipping 12.00; total 35.90
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 20.25 | 20.25 | Correcto |
| discount | 0.00 | 0.00 | Correcto |
| igv | 3.65 | 3.65 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 35.90 | 35.90 | Correcto |
