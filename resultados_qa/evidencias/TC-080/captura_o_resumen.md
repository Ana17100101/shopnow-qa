# TC-080: Rechazar la página 0

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-05
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=0
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER
- **Resultado obtenido:** GET /orders?page=0 → 400 INVALID_PARAMETER. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
