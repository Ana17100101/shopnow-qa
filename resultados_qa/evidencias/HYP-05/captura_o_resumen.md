# HYP-05: Reintento al agregar un producto

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 14 ms
- **Resultado esperado:** El carrito tiene 2 unidades, no 4
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Original: HTTP | 200 | 200 | Correcto |
| Reintento: HTTP | 200 | 200 | Correcto |
| Carrito de A | P01×2 | P01×2 | Correcto |
