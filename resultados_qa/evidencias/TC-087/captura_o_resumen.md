# TC-087: Consultar el detalle de un producto con descuento

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-07
- **Riesgo:** Precio y disponibilidad en el catálogo (P2)
- **Tiempo:** 6 ms
- **Pasos:** 1. Enviar GET /products/P03
- **Datos de entrada:** productId=P03
- **Resultado esperado:** HTTP 200; id P03, name "Mouse", price "40.00", stock 5, availability DISPONIBLE y category accesorios; tiene description; currentDiscount.percentage 10
- **Resultado obtenido:** GET /products/P03 → 200. 9 de 9 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| id | P03 | P03 | Correcto |
| name | Mouse | Mouse | Correcto |
| price | 40.00 | 40.00 | Correcto |
| stock | 5 | 5 | Correcto |
| availability | DISPONIBLE | DISPONIBLE | Correcto |
| category | accesorios | accesorios | Correcto |
| currentDiscount.percentage | 10 | 10 | Correcto |
| Tiene description | se cumple | se cumple | Correcto |
