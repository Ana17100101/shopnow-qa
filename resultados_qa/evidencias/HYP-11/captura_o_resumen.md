# HYP-11: Un pedido vence mientras otro cliente compra la misma unidad

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 26 ms
- **Resultado esperado:** Stock 0 si B recibe 201; 1 si recibe 409
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; POST /orders → 201; POST /orders → 201; GET /orders/{id} → 200; GET /products/P21 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido de A | 201 | 201 | Correcto |
| B recibe 201 o 409 | se cumple | se cumple | Correcto |
| Pedido de A | CANCELADO | CANCELADO | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
