# TC-023: Actualizar a la cantidad máxima

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-03
- **Riesgo:** Operaciones básicas del carrito (P2)
- **Tiempo:** 9 ms
- **Pasos:** 1. Enviar PATCH /cart/items/P01. 2. Consultar GET /cart
- **Datos de entrada:** quantity=5
- **Resultado esperado:** HTTP 200; P01 queda con quantity 5, no 7
- **Resultado obtenido:** POST /cart/items → 200; PATCH /cart/items/P01 → 200; GET /cart → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito de A | P01×5 | P01×5 | Correcto |
