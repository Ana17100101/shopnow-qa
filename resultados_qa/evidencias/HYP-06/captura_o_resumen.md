# HYP-06: Reintento de un pedido vencido

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 14 ms
- **Resultado esperado:** 200 con el mismo id, estado CANCELADO y stock 10
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; POST /orders → 200; GET /orders → 200; GET /products/P01 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Reintento: HTTP | 200 | 200 | Correcto |
| Mismo id | 3574ad46-5cca-4c3e-b0ca-d90eca67347b | 3574ad46-5cca-4c3e-b0ca-d90eca67347b | Correcto |
| Estado | CANCELADO | CANCELADO | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
