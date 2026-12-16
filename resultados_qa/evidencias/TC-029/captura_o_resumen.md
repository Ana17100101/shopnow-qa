# TC-029: Consultar solo el carrito propio

- **Estado:** PASSED
- **Trazabilidad:** HU-02A / AC-06
- **Riesgo:** Acceso a datos de otro cliente (P1)
- **Tiempo:** 13 ms
- **Pasos:** 1. Enviar GET /cart con la credencial de B
- **Datos de entrada:** Cliente luis.rojas@dominio.com
- **Resultado esperado:** HTTP 200; contiene solo P03 con quantity 1; no aparece P01
- **Resultado obtenido:** POST /cart/items → 200; POST /cart/items → 200; GET /cart → 200. 2 de 2 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Carrito de B | P03×1 | P03×1 | Correcto |
