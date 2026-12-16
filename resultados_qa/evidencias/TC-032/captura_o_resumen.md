# TC-032: Comprobar que el carrito no reserva stock

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-07
- **Riesgo:** Stock en el carrito (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Agregar P01. 2. Consultar GET /products/P01. 3. Eliminar P01 del carrito. 4. Consultar GET /products/P01
- **Datos de entrada:** productId=P01, quantity=5
- **Resultado esperado:** El stock de P01 es 10 en los pasos 2 y 4
- **Resultado obtenido:** POST /cart/items → 200; GET /products/P01 → 200; DELETE /cart/items/P01 → 200; GET /products/P01 → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
| Eliminar: HTTP | 200 | 200 | Correcto |
| Stock de P01 | 10 | 10 | Correcto |
