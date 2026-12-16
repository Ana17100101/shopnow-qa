# HYP-06: Reintento de un pedido vencido

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 12 ms
- **Resultado esperado:** 200 con el mismo id, estado CANCELADO y stock 10
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; POST /orders → 200; GET /orders → 200; GET /products/P01 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Reintento: HTTP | 200 | 200 | Correcto |
| Mismo id | c47aca0a-f3f0-425f-96f0-40acd0366282 | c47aca0a-f3f0-425f-96f0-40acd0366282 | Correcto |
| Estado | CANCELADO | CANCELADO | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
