# TC-074: Incluir pedidos en todos los estados

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-02
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; totalItems 3; O1 CANCELADO, O2 CONFIRMADO y O3 PENDIENTE
- **Resultado obtenido:** GET /orders?page=1 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| totalItems | 3 | 3 | Correcto |
| Estado del pedido CANCELADO | CANCELADO | CANCELADO | Correcto |
| Estado del pedido CONFIRMADO | CONFIRMADO | CONFIRMADO | Correcto |
| Estado del pedido PENDIENTE | PENDIENTE | PENDIENTE | Correcto |
