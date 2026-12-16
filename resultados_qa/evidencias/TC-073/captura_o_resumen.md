# TC-073: Mostrar únicamente los pedidos propios

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-01; HU-04 / AC-07
- **Riesgo:** Acceso a datos de otro cliente (P1)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar GET /orders con la credencial de A. 2. Enviar GET /orders con la credencial de B
- **Datos de entrada:** Clientes ana.perez@dominio.com y luis.rojas@dominio.com
- **Resultado esperado:** HTTP 200 en ambas; A ve solo O1 y B ve solo O4
- **Resultado obtenido:** GET /orders → 200; GET /orders → 200. 4 de 4 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Cliente A: HTTP | 200 | 200 | Correcto |
| Cliente B: HTTP | 200 | 200 | Correcto |
| Historial de A | 3a600262-3815-4ccb-b6e8-c1d497fa7e78 | 3a600262-3815-4ccb-b6e8-c1d497fa7e78 | Correcto |
| Historial de B | 56d34759-e74c-4041-96a2-38c5a3bbbe09 | 56d34759-e74c-4041-96a2-38c5a3bbbe09 | Correcto |
