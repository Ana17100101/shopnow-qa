# TC-065: Ocultar el pedido de otro cliente

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-10
- **Riesgo:** Acceso a datos de otro cliente (P1)
- **Tiempo:** 15 ms
- **Pasos:** 1. Enviar GET /orders/{id de O2} con la credencial de A
- **Datos de entrada:** id de O2; cliente ana.perez@dominio.com
- **Resultado esperado:** HTTP 404; code ORDER_NOT_FOUND; mensaje "El pedido no fue encontrado."; no se muestra ningún dato de O2
- **Resultado obtenido:** GET /orders/{id} → 404 ORDER_NOT_FOUND. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 404 | 404 | Correcto |
| Respuesta: code | ORDER_NOT_FOUND | ORDER_NOT_FOUND | Correcto |
| Respuesta: message | El pedido no fue encontrado. | El pedido no fue encontrado. | Correcto |
| No muestra datos de O2 | se cumple | se cumple | Correcto |
