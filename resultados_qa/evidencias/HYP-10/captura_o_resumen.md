# HYP-10: Dos clientes compran los mismos productos en orden inverso

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 60 ms
- **Resultado esperado:** Sin 500 ni 504; P01 y P06 terminan con stock 0
- **Resultado obtenido:** … POST /cart/items → 200; POST /cart/items → 200; POST /orders → 201; POST /orders → 201; GET /products/P01 → 200; GET /products/P06 → 200. 7 de 7 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Ronda 1: códigos HTTP | 201, 201 | 201, 201 | Correcto |
| Ronda 2: códigos HTTP | 201, 201 | 201, 201 | Correcto |
| Ronda 3: códigos HTTP | 201, 201 | 201, 201 | Correcto |
| Ronda 4: códigos HTTP | 201, 201 | 201, 201 | Correcto |
| Ronda 5: códigos HTTP | 201, 201 | 201, 201 | Correcto |
| Stock de P01 | 0 | 0 | Correcto |
| Stock de P06 | 0 | 0 | Correcto |
