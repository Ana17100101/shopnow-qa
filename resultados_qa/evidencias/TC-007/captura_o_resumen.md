# TC-007: Rechazar una página no numérica

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 12 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** page=abc
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER
- **Resultado obtenido:** GET /products?page=abc → 400 INVALID_PARAMETER. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
