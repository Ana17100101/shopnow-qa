# TC-109: Separar las claves de dos clientes

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-10; HU-03 / AC-18
- **Riesgo:** Pedidos duplicados (P1)
- **Tiempo:** 22 ms
- **Pasos:** 1. Enviar POST /orders con la credencial de A. 2. Enviar POST /orders con la credencial de B. 3. Consultar GET /orders con cada credencial
- **Datos de entrada:** Idempotency-Key=K-007 en ambas; A: expectedTotal=130.00, expectedPrices=P01:100.00; B: expectedTotal=35.60, expectedPrices=P06:20.00; shippingAddress=D1
- **Resultado esperado:** Pasos 1 y 2: HTTP 201 con ids distintos. Paso 3: cada cliente ve solo su pedido
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; POST /orders → 201; POST /orders → 201; GET /orders → 200; GET /orders → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Paso 1: HTTP | 201 | 201 | Correcto |
| Paso 2: HTTP | 201 | 201 | Correcto |
| Los ids son distintos | se cumple | se cumple | Correcto |
| Historial de A | 731479e7-c9f4-4da2-bf85-d647a1c0cb05 | 731479e7-c9f4-4da2-bf85-d647a1c0cb05 | Correcto |
| Historial de B | 27124cb9-9582-4f34-8287-f3eb6ad55069 | 27124cb9-9582-4f34-8287-f3eb6ad55069 | Correcto |
