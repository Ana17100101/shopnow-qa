# HYP-04: Reintento con los campos del JSON en otro orden

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 13 ms
- **Resultado esperado:** 200 con el mismo id
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; POST /orders → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Original: HTTP | 201 | 201 | Correcto |
| Reintento: HTTP | 200 | 200 | Correcto |
| Mismo id | 77459e6d-a2b5-4a78-b2a3-59b9b1168850 | 77459e6d-a2b5-4a78-b2a3-59b9b1168850 | Correcto |
