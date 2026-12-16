# TC-078: Pasar a una segunda página con 6 pedidos

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-05
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar GET /orders con page=1. 2. Enviar GET /orders con page=2
- **Datos de entrada:** page=1 y page=2
- **Resultado esperado:** HTTP 200 en ambas; la página 1 muestra O6 a O2 y la 2 solo O1; totalPages 2
- **Resultado obtenido:** GET /orders?page=1 → 200; GET /orders?page=2 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Página 1: HTTP | 200 | 200 | Correcto |
| Página 2: HTTP | 200 | 200 | Correcto |
| Página 1: O6 a O2 | bcbe5155-fc8e-479b-a822-e7bd32dff907, 1609124f-f132-40af-b74f-a7bbe16207b6, 4ad6f627-e228-42fa-bc8b-3c29dffb14eb, b24a2cf3-9bd4-4a3a-bf7e-56b73f837d49, 95687d0f-de7b-4513-a03b-5f8b1cafe60f | bcbe5155-fc8e-479b-a822-e7bd32dff907, 1609124f-f132-40af-b74f-a7bbe16207b6, 4ad6f627-e228-42fa-bc8b-3c29dffb14eb, b24a2cf3-9bd4-4a3a-bf7e-56b73f837d49, 95687d0f-de7b-4513-a03b-5f8b1cafe60f | Correcto |
| Página 2: O1 | 7229ddf7-d3b6-43e3-898d-487b0feb8290 | 7229ddf7-d3b6-43e3-898d-487b0feb8290 | Correcto |
| totalPages | 2 | 2 | Correcto |
