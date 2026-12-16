# TC-034: Calcular el importe de un carrito vacío

- **Estado:** PASSED
- **Trazabilidad:** HU-02B / AC-06
- **Riesgo:** Casos poco frecuentes del carrito (P3)
- **Tiempo:** 5 ms
- **Pasos:** 1. Enviar GET /cart/summary
- **Datos de entrada:** 0 productos
- **Resultado esperado:** HTTP 200; los cinco importes son "0.00", incluido el envío
- **Resultado obtenido:** GET /cart/summary → 200. 6 de 6 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| subtotal | 0.00 | 0.00 | Correcto |
| discount | 0.00 | 0.00 | Correcto |
| igv | 0.00 | 0.00 | Correcto |
| shipping | 0.00 | 0.00 | Correcto |
| total | 0.00 | 0.00 | Correcto |
