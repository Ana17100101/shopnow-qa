# TC-031: Rechazar la consulta sin credencial

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-06
- **Riesgo:** Acceso sin credencial (P2)
- **Tiempo:** 5 ms
- **Pasos:** 1. Enviar GET /cart sin la cabecera Authorization
- **Datos de entrada:** Authorization: ausente
- **Resultado esperado:** HTTP 401; code UNAUTHORIZED; la respuesta no contiene items
- **Resultado obtenido:** POST /cart/items → 200; GET /cart → 401 UNAUTHORIZED. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 401 | 401 | Correcto |
| Respuesta: code | UNAUTHORIZED | UNAUTHORIZED | Correcto |
| La respuesta no contiene items | se cumple | se cumple | Correcto |
