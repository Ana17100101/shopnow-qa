# HYP-04: Reintento con los campos del JSON en otro orden

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 9 ms
- **Resultado esperado:** 200 con el mismo id
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; POST /orders → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Original: HTTP | 201 | 201 | Correcto |
| Reintento: HTTP | 200 | 200 | Correcto |
| Mismo id | bdf59ac4-50f3-4a96-ab51-cb545993a675 | bdf59ac4-50f3-4a96-ab51-cb545993a675 | Correcto |
