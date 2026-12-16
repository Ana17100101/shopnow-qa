# TC-008: Mostrar como agotado un producto sin stock

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-03
- **Riesgo:** Precio y disponibilidad en el catálogo (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /products. 2. Buscar P02 en la lista
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; P02 está en la lista con stock 0 y availability AGOTADO
- **Resultado obtenido:** GET /products?page=1 → 200. 3 de 3 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Stock de P02 | 0 | 0 | Correcto |
| Disponibilidad de P02 | AGOTADO | AGOTADO | Correcto |
