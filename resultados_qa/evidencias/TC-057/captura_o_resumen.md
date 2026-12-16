# TC-057: Vender la última unidad a un solo cliente

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-03; HU-03 / AC-07
- **Riesgo:** Stock y transacción al crear el pedido (P1)
- **Tiempo:** 126 ms
- **Pasos:** 1. Enviar POST /orders con A y con B al mismo tiempo. 2. Consultar GET /products/P21
- **Datos de entrada:** expectedTotal=82.80 en ambas; claves K-A01 y K-B01; expectedPrices=P21:60.00; shippingAddress=D1
- **Resultado esperado:** Una respuesta es HTTP 201 y la otra HTTP 409 con code INSUFFICIENT_STOCK; P21 queda con stock 0, nunca negativo
- **Resultado obtenido:** … GET /products/P21 → 200; POST /cart/items → 200; POST /cart/items → 200; POST /orders → 201; POST /orders → 409 INSUFFICIENT_STOCK; GET /products/P21 → 200. 60 de 60 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
| Códigos HTTP | 201, 409 | 201, 409 | Correcto |
| code del rechazo | INSUFFICIENT_STOCK | INSUFFICIENT_STOCK | Correcto |
| Stock de P21 | 0 | 0 | Correcto |
