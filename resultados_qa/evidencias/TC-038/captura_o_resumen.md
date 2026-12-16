# TC-038: Evaluar el tope sobre el subtotal del pedido y no del producto

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-03
- **Riesgo:** Descuentos y desglose del importe (P1)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P01 a S/ 100.00 sin descuento; P15 a S/ 100.00 con 31%
- **Resultado esperado:** HTTP 200; subtotal 200.00; discount 31.00; igv 30.42; shipping 12.00; total 211.42
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 200.00 | 200.00 | Correcto |
| discount | 31.00 | 31.00 | Correcto |
| igv | 30.42 | 30.42 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 211.42 | 211.42 | Correcto |
