# TC-066: Consultar un pedido inexistente

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-10
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar GET /orders/00000000-0000-4000-8000-000000000000
- **Datos de entrada:** orderId=00000000-0000-4000-8000-000000000000
- **Resultado esperado:** HTTP 404; code ORDER_NOT_FOUND; mensaje "El pedido no fue encontrado."
- **Resultado obtenido:** GET /orders/{id} → 404 ORDER_NOT_FOUND. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 404 | 404 | Correcto |
| Respuesta: code | ORDER_NOT_FOUND | ORDER_NOT_FOUND | Correcto |
| Respuesta: message | El pedido no fue encontrado. | El pedido no fue encontrado. | Correcto |
