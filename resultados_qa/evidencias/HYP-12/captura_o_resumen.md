# HYP-12: El precio cambia después de la compra

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 25 ms
- **Resultado esperado:** El pedido conserva el precio 100.00 y el total 130.00
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precio | 100.00 | 100.00 | Correcto |
| Total | 130.00 | 130.00 | Correcto |
