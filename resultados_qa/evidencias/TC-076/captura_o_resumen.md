# TC-076: Ordenar del pedido más reciente al más antiguo

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-04
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 11 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; el orden es O3, O2, O1
- **Resultado obtenido:** GET /orders?page=1 → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Orden O3, O2, O1 | 1f07520d-ffa9-46ca-b978-04457f1d5dcd, b154fe4d-5da7-45c6-a76d-78dd566c43b4, 6ba6bbe8-a1cd-4e99-b5f8-dd5c812a5e8d | 1f07520d-ffa9-46ca-b978-04457f1d5dcd, b154fe4d-5da7-45c6-a76d-78dd566c43b4, 6ba6bbe8-a1cd-4e99-b5f8-dd5c812a5e8d | Correcto |
