# HYP-02: Reintento después de perder la conexión

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 37 ms
- **Resultado esperado:** El reintento devuelve 200 con el único pedido; no devuelve EMPTY_CART
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 200; GET /orders → 200; GET /products/P01 → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Reintento: HTTP | 200 | 200 | Correcto |
| Historial | 4014e272-3b89-4b83-9292-6d7501be17d9 | 4014e272-3b89-4b83-9292-6d7501be17d9 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
