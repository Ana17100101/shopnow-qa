# HYP-20: Enviar el identificador de otro cliente

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 15 ms
- **Resultado esperado:** 400 en el pedido; GET /cart muestra el carrito de A
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; POST /orders → 400 INVALID_PARAMETER; GET /cart?customerId=B → 200; GET /orders → 200; GET /orders → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
| Carrito mostrado | P01×1 | P01×1 | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
| Cantidad de pedidos de B | 0 | 0 | Correcto |
