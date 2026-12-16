# HYP-16: La cantidad cambia en otro dispositivo antes de confirmar

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 13 ms
- **Resultado esperado:** 409 PRICE_CHANGED con un total de 236.00
- **Resultado obtenido:** POST /cart/items → 200; PATCH /cart/items/P01 → 200; POST /orders → 409 PRICE_CHANGED; GET /orders → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Otra sesión: HTTP | 200 | 200 | Correcto |
| Respuesta: HTTP | 409 | 409 | Correcto |
| Respuesta: code | PRICE_CHANGED | PRICE_CHANGED | Correcto |
| Total actualizado | 236.00 | 236.00 | Correcto |
| Cantidad de pedidos de A | 0 | 0 | Correcto |
