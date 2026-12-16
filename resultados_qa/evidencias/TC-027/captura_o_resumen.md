# TC-027: Eliminar un producto del carrito

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-05
- **Riesgo:** Operaciones básicas del carrito (P2)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar DELETE /cart/items/P01. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01
- **Resultado esperado:** HTTP 200; el carrito contiene solo P03 con quantity 1
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; DELETE /cart/items/P01 → 200; GET /cart → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito de A | P03×1 | P03×1 | Correcto |
