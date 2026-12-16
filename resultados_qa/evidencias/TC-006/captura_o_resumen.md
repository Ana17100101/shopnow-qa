# TC-006: Rechazar la página 0

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-02
- **Riesgo:** Consultas vacías, inválidas o inexistentes (P4)
- **Tiempo:** 7 ms
- **Pasos:** 1. Enviar GET /products
- **Datos de entrada:** page=0
- **Resultado esperado:** HTTP 400; code INVALID_PARAMETER
- **Resultado obtenido:** GET /products?page=0 → 400 INVALID_PARAMETER. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 400 | 400 | Correcto |
| Respuesta: code | INVALID_PARAMETER | INVALID_PARAMETER | Correcto |
