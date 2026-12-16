# HYP-18: Caracteres especiales en la dirección

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 18 ms
- **Resultado esperado:** El texto guardado es igual al enviado
- **Resultado obtenido:** POST /cart/items → 200; POST /orders → 201; GET /orders/{id} → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 201 | 201 | Correcto |
| addressLine | Av. O'Higgins 100 <b>Dpto. 2</b> 😀 | Av. O'Higgins 100 <b>Dpto. 2</b> 😀 | Correcto |
