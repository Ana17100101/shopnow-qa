# HYP-13: Vencimiento cerca de la medianoche

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 19 ms
- **Resultado esperado:** expiresAt equivale a las 00:15 del día siguiente, hora de Perú
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200; GET /orders/{id} → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| createdAt (UTC) | 2026-12-16 04:45:00 | 2026-12-16 04:45:00 | Correcto |
| expiresAt (UTC) | 2026-12-16 05:15:00 | 2026-12-16 05:15:00 | Correcto |
| Estado a los 29 min | PENDIENTE | PENDIENTE | Correcto |
| Estado a los 30 min | CANCELADO | CANCELADO | Correcto |
