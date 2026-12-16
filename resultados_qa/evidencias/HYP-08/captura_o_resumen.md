# HYP-08: Agregar unidades desde dos dispositivos a la vez

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 8 ms
- **Resultado esperado:** Un 200, un 422 MAX_QUANTITY_EXCEEDED y 3 unidades
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 422 MAX_QUANTITY_EXCEEDED; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Códigos HTTP | 200, 422 | 200, 422 | Correcto |
| code del rechazo | MAX_QUANTITY_EXCEEDED | MAX_QUANTITY_EXCEEDED | Correcto |
| Carrito de A | P01×3 | P01×3 | Correcto |
