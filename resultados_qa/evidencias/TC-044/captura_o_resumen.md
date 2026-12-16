# TC-044: Redondear hacia arriba el medio céntimo del descuento

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-07
- **Riesgo:** Redondeo (P1)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** P22 a S/ 33.35 con 10%; descuento sin redondear 3.335
- **Resultado esperado:** HTTP 200; subtotal 33.35; discount 3.34; igv 5.40; shipping 12.00; total 47.41
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 33.35 | 33.35 | Correcto |
| discount | 3.34 | 3.34 | Correcto |
| igv | 5.40 | 5.40 | Correcto |
| shipping | 12.00 | 12.00 | Correcto |
| total | 47.41 | 47.41 | Correcto |
