# TC-105: Evaluar el envío gratuito con el descuento ya redondeado

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-04; HU-02B / AC-09
- **Riesgo:** Costo de envío (P1)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** Descuento sin redondear 10.004; neto sin redondear 199.996
- **Resultado esperado:** HTTP 200; subtotal 210.00; discount 10.00; igv 36.00; shipping 0.00; total 236.00; el total no es 248.00
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 210.00 | 210.00 | Correcto |
| discount | 10.00 | 10.00 | Correcto |
| igv | 36.00 | 36.00 | Correcto |
| shipping | 0.00 | 0.00 | Correcto |
| total | 236.00 | 236.00 | Correcto |
