# HYP-21: Credencial vencida o alterada

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 12 ms
- **Resultado esperado:** 401 UNAUTHORIZED en todos los casos
- **Resultado obtenido:** POST /cart/items → 200; GET /cart → 401 UNAUTHORIZED; POST /orders → 401 UNAUTHORIZED; GET /cart → 401 UNAUTHORIZED; POST /orders → 401 UNAUTHORIZED; GET /orders → 200. 9 de 9 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| GET /cart, token vencido: HTTP | 401 | 401 | Correcto |
| GET /cart, token vencido: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| POST /orders, token vencido: HTTP | 401 | 401 | Correcto |
| POST /orders, token vencido: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| GET /cart, token alterado: HTTP | 401 | 401 | Correcto |
| GET /cart, token alterado: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| POST /orders, token alterado: HTTP | 401 | 401 | Correcto |
| POST /orders, token alterado: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
