# TC-076: Ordenar del pedido más reciente al más antiguo

- **Estado:** PASSED
- **Trazabilidad:** HU-04 / AC-04
- **Riesgo:** Historial y detalle de pedidos propios (P3)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar GET /orders
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; el orden es O3, O2, O1
- **Resultado obtenido:** GET /orders?page=1 → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Orden O3, O2, O1 | d0234ed8-0261-4f4d-b697-c8d4a2e7e259, 8b0e2f69-c6d4-45f3-9560-734622d6ac86, de393de9-b3a7-4dec-a12d-dc32d59c1f2d | d0234ed8-0261-4f4d-b697-c8d4a2e7e259, 8b0e2f69-c6d4-45f3-9560-734622d6ac86, de393de9-b3a7-4dec-a12d-dc32d59c1f2d | Correcto |
