# TC-061: Crear un solo pedido con dos solicitudes simultáneas

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-05
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 104 ms
- **Pasos:** 1. Enviar 2 POST /orders al mismo tiempo. 2. Consultar GET /orders. 3. Consultar GET /products/P01
- **Datos de entrada:** Idempotency-Key=K-002, expectedTotal=130.00 en ambas; expectedPrices=P01:100.00; shippingAddress=D1
- **Resultado esperado:** Ambas respuestas tienen el mismo id: una HTTP 201 y otra HTTP 200; el historial tiene 1 pedido; P01 queda con stock 9
- **Resultado obtenido:** … GET /products/P01 → 200; POST /cart/items → 200; POST /orders → 201; POST /orders → 200; GET /orders → 200; GET /products/P01 → 200. 80 de 80 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Códigos HTTP | 200, 201 | 200, 201 | Correcto |
| Mismo id | se cumple | se cumple | Correcto |
| Cantidad de pedidos de A | 1 | 1 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
