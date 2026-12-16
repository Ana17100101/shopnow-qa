# TC-072: No restaurar el carrito después de la cancelación

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-13
- **Riesgo:** Carrito después de una cancelación (P3)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /orders. 2. Adelantar el reloj. 3. Consultar el pedido. 4. Consultar GET /cart
- **Datos de entrada:** expectedTotal=236.00; 30 min 0 s desde la creación; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Paso 1: HTTP 201. Paso 3: status CANCELADO. Paso 4: el carrito sigue vacío
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200; GET /cart → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 201 | 201 | Correcto |
| Paso 3: estado | CANCELADO | CANCELADO | Correcto |
| Carrito de A | vacío | vacío | Correcto |
