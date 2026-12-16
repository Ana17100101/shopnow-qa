# TC-090: Rechazar un identificador con formato inválido

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-08
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 8 ms
- **Pasos:** 1. Enviar GET /products/ABC
- **Datos de entrada:** productId=ABC
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER
- **Resultado obtenido:** GET /products/ABC → 400 INVALID_PARAMETER. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
