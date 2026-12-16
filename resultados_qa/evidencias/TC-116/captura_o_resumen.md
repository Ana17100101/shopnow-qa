# TC-116: Comprar 5 unidades de un producto ya comprado en otro pedido

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-08
- **Riesgo:** Condiciones para crear el pedido (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Enviar POST /orders. 3. Consultar GET /products/P01
- **Datos de entrada:** Paso 1: productId=P01, quantity=5. Paso 2: expectedTotal=590.00; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Paso 1: HTTP 200. Paso 2: HTTP 201; P01 con quantity 5; total 590.00. Paso 3: stock 0
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 200 | 200 | Correcto |
| Paso 2: HTTP | 201 | 201 | Correcto |
| Productos del pedido | P01×5 | P01×5 | Correcto |
| Total | 590.00 | 590.00 | Correcto |
| Stock de P01 | 0 | 0 | Correcto |
