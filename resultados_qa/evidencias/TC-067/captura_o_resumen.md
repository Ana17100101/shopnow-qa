# TC-067: Rechazar la consulta de un pedido sin credencial

- **Estado:** PASSED
- **Trazabilidad:** HU-03 / AC-09
- **Riesgo:** Acceso sin credencial (P2)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar GET /orders/{id de O1} sin la cabecera Authorization
- **Datos de entrada:** Authorization: ausente
- **Resultado esperado:** HTTP 401; code UNAUTHORIZED; no se muestra ningún dato de O1
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /products/P01 → 200; GET /orders/{id} → 401 UNAUTHORIZED. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Precondición: pedido creado | 201 | 201 | Correcto |
| Stock de P01 | 9 | 9 | Correcto |
| Respuesta: HTTP | 401 | 401 | Correcto |
| Respuesta: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| No muestra datos de O1 | se cumple | se cumple | Correcto |
