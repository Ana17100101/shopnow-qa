# HYP-19: Formato de los importes según el idioma

- **Estado:** PASSED
- **Trazabilidad:** Sesiones exploratorias
- **Tiempo:** 12 ms
- **Resultado esperado:** Siempre punto decimal y sin separador de miles
- **Resultado obtenido:** POST /cart/items → 200; GET /cart/summary → 200; GET /cart/summary → 200; GET /cart/summary → 200. 18 de 18 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| es-PE: subtotal | se cumple | se cumple | Correcto |
| es-PE: discount | se cumple | se cumple | Correcto |
| es-PE: igv | se cumple | se cumple | Correcto |
| es-PE: shipping | se cumple | se cumple | Correcto |
| es-PE: total | se cumple | se cumple | Correcto |
| es-PE: subtotal | 1234.50 | 1234.50 | Correcto |
| es-ES: subtotal | se cumple | se cumple | Correcto |
| es-ES: discount | se cumple | se cumple | Correcto |
| es-ES: igv | se cumple | se cumple | Correcto |
| es-ES: shipping | se cumple | se cumple | Correcto |
| es-ES: total | se cumple | se cumple | Correcto |
| es-ES: subtotal | 1234.50 | 1234.50 | Correcto |
| en-US: subtotal | se cumple | se cumple | Correcto |
| en-US: discount | se cumple | se cumple | Correcto |
| en-US: igv | se cumple | se cumple | Correcto |
| en-US: shipping | se cumple | se cumple | Correcto |
| en-US: total | se cumple | se cumple | Correcto |
| en-US: subtotal | 1234.50 | 1234.50 | Correcto |
