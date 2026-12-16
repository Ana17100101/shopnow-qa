# HYP-09: Agregar un producto mientras se crea el pedido

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 50 ms
- **Resultado esperado:** P06 siempre queda en el carrito y nunca entra en el pedido
- **Resultado obtenido:** … POST /cart/items → 200; GET /cart → 200; POST /cart/items → 200; POST /orders → 201; POST /cart/items → 200; GET /cart → 200. 34 de 34 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Ronda 1: agregar P06 | 200 | 200 | Correcto |
| Ronda 1: carrito | P01×1, P06×1 | P01×1, P06×1 | Correcto |
| Ronda 1: pedido rechazado: HTTP | 400 | 400 | Correcto |
| Ronda 1: pedido rechazado: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Ronda 2: agregar P06 | 200 | 200 | Correcto |
| Ronda 2: carrito | P06×1 | P06×1 | Correcto |
| Ronda 2: pedido | P01×1 | P01×1 | Correcto |
| Ronda 3: agregar P06 | 200 | 200 | Correcto |
| Ronda 3: carrito | P01×1, P06×1 | P01×1, P06×1 | Correcto |
| Ronda 3: pedido rechazado: HTTP | 400 | 400 | Correcto |
| Ronda 3: pedido rechazado: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Ronda 4: agregar P06 | 200 | 200 | Correcto |
| Ronda 4: carrito | P06×1 | P06×1 | Correcto |
| Ronda 4: pedido | P01×1 | P01×1 | Correcto |
| Ronda 5: agregar P06 | 200 | 200 | Correcto |
| Ronda 5: carrito | P01×1, P06×1 | P01×1, P06×1 | Correcto |
| Ronda 5: pedido rechazado: HTTP | 400 | 400 | Correcto |
| Ronda 5: pedido rechazado: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Ronda 6: agregar P06 | 200 | 200 | Correcto |
| Ronda 6: carrito | P06×1 | P06×1 | Correcto |
| Ronda 6: pedido | P01×1 | P01×1 | Correcto |
| Ronda 7: agregar P06 | 200 | 200 | Correcto |
| Ronda 7: carrito | P06×1 | P06×1 | Correcto |
| Ronda 7: pedido | P01×1 | P01×1 | Correcto |
| Ronda 8: agregar P06 | 200 | 200 | Correcto |
| Ronda 8: carrito | P01×1, P06×1 | P01×1, P06×1 | Correcto |
| Ronda 8: pedido rechazado: HTTP | 400 | 400 | Correcto |
| Ronda 8: pedido rechazado: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Ronda 9: agregar P06 | 200 | 200 | Correcto |
| Ronda 9: carrito | P06×1 | P06×1 | Correcto |
| Ronda 9: pedido | P01×1 | P01×1 | Correcto |
| Ronda 10: agregar P06 | 200 | 200 | Correcto |
| Ronda 10: carrito | P06×1 | P06×1 | Correcto |
| Ronda 10: pedido | P01×1 | P01×1 | Correcto |
