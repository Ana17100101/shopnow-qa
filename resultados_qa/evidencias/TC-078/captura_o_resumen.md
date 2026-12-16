# TC-078: Pasar a una segunda página con 6 pedidos

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-05
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 14 ms
- **Pasos:** 1. Enviar GET /orders con page=1. 2. Enviar GET /orders con page=2
- **Datos de entrada:** page=1 y page=2
- **Resultado esperado:** HTTP 200 en ambas; la página 1 muestra O6 a O2 y la 2 solo O1; totalPages 2
- **Resultado obtenido:** GET /orders?page=1 → 200; GET /orders?page=2 → 200. 5 de 5 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Página 1: HTTP | 200 | 200 | Correcto |
| Página 2: HTTP | 200 | 200 | Correcto |
| Página 1: O6 a O2 | bb536999-fd1f-4d7a-94e3-09d932f2bc3d, 7695f3f8-e358-427a-aa5e-992c9fefda73, e1e8fd25-aac3-4c02-915f-c47ff7b75d58, cb18d7e9-dcbc-4a46-8a64-531737a904c9, 9bb8c03d-055c-48c1-b9c9-4a9a2a18743e | bb536999-fd1f-4d7a-94e3-09d932f2bc3d, 7695f3f8-e358-427a-aa5e-992c9fefda73, e1e8fd25-aac3-4c02-915f-c47ff7b75d58, cb18d7e9-dcbc-4a46-8a64-531737a904c9, 9bb8c03d-055c-48c1-b9c9-4a9a2a18743e | Correcto |
| Página 2: O1 | 5bf6a53a-3d6e-4b2c-bc2a-c0a565b3bace | 5bf6a53a-3d6e-4b2c-bc2a-c0a565b3bace | Correcto |
| totalPages | 2 | 2 | Correcto |
