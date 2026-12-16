# TC-082: Rechazar la consulta del historial sin credencial

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-07
- **Riesgo:** Acceso sin credencial (P2)
- **Tiempo:** 4 ms
- **Pasos:** 1. Enviar GET /orders sin la cabecera Authorization
- **Datos de entrada:** Authorization: ausente
- **Resultado esperado:** HTTP 401; code UNAUTHORIZED; la respuesta no contiene items
- **Resultado obtenido:** GET /orders → 401 UNAUTHORIZED. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 401 | 401 | Correcto |
| Respuesta: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| La respuesta no contiene items | se cumple | se cumple | Correcto |
