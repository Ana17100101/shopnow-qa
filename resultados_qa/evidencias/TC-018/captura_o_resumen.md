# TC-018: Sumar unidades hasta llegar a 5

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-02
- **Riesgo:** Operaciones básicas del carrito (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar POST /cart/items. 2. Consultar GET /cart
- **Datos de entrada:** productId=P01, quantity=2
- **Resultado esperado:** HTTP 200; una sola línea de P01 con quantity 5
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito de A | P01×5 | P01×5 | Correcto |
