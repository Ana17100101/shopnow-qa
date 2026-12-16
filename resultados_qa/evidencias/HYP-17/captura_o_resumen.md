# HYP-17: Producto repetido en expectedPrices

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 14 ms
- **Resultado esperado:** 400 INVALID_PARAMETER
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 400 INVALID_PARAMETER; GET /orders → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
