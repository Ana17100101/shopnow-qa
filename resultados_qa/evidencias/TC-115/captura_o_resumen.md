# TC-115: Crear un solo pedido con dos solicitudes simultáneas y claves distintas

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-05; HU-03 / AC-20
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 105 ms
- **Pasos:** 1. Enviar 2 POST /orders al mismo tiempo. 2. Consultar GET /orders. 3. Consultar GET /products/P01
- **Datos de entrada:** Claves K-009 y K-010; expectedTotal=130.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Una respuesta es HTTP 201 y la otra HTTP 409 con code PENDING_ORDER_EXISTS; el historial tiene 1 pedido; P01 queda con stock 9
- **Resultado obtenido:** … GET /products/P01 → 200; POST /cart/items → 200; POST /orders → 409 PENDING_ORDER_EXISTS; POST /orders → 201; GET /orders → 200; GET /products/P01 → 200. 80 de 80 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | PENDING_ORDER_EXISTS | PENDING_ORDER_EXISTS | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
