# TC-001: Verificar los campos del listado

- **Estado:** PASSED
- **Trazabilidad:** HU-01 / AC-01
- **Riesgo:** Precio y disponibilidad en el catálogo (P2)
- **Tiempo:** 10 ms
- **Pasos:** 1. Enviar GET /products. 2. Revisar los campos de cada producto
- **Datos de entrada:** page=1
- **Resultado esperado:** HTTP 200; items contiene P01 a P05; cada uno tiene id, name, description, price, category, stock y availability; P01 muestra name "Teclado"
- **Resultado obtenido:** GET /products?page=1 → 200. 38 de 38 comprobaciones correctas

| Comprobación | Esperado | Obtenido | Resultado |
|---|---|---|---|
| Respuesta: HTTP | 200 | 200 | Correcto |
| Productos de la página | P01, P02, P03, P04, P05 | P01, P02, P03, P04, P05 | Correcto |
| P01 incluye id | se cumple | se cumple | Correcto |
| P01 incluye name | se cumple | se cumple | Correcto |
| P01 incluye description | se cumple | se cumple | Correcto |
| P01 incluye price | se cumple | se cumple | Correcto |
| P01 incluye category | se cumple | se cumple | Correcto |
| P01 incluye stock | se cumple | se cumple | Correcto |
| P01 incluye availability | se cumple | se cumple | Correcto |
| P02 incluye id | se cumple | se cumple | Correcto |
| P02 incluye name | se cumple | se cumple | Correcto |
| P02 incluye description | se cumple | se cumple | Correcto |
| P02 incluye price | se cumple | se cumple | Correcto |
| P02 incluye category | se cumple | se cumple | Correcto |
| P02 incluye stock | se cumple | se cumple | Correcto |
| P02 incluye availability | se cumple | se cumple | Correcto |
| P03 incluye id | se cumple | se cumple | Correcto |
| P03 incluye name | se cumple | se cumple | Correcto |
| P03 incluye description | se cumple | se cumple | Correcto |
| P03 incluye price | se cumple | se cumple | Correcto |
| P03 incluye category | se cumple | se cumple | Correcto |
| P03 incluye stock | se cumple | se cumple | Correcto |
| P03 incluye availability | se cumple | se cumple | Correcto |
| P04 incluye id | se cumple | se cumple | Correcto |
| P04 incluye name | se cumple | se cumple | Correcto |
| P04 incluye description | se cumple | se cumple | Correcto |
| P04 incluye price | se cumple | se cumple | Correcto |
| P04 incluye category | se cumple | se cumple | Correcto |
| P04 incluye stock | se cumple | se cumple | Correcto |
| P04 incluye availability | se cumple | se cumple | Correcto |
| P05 incluye id | se cumple | se cumple | Correcto |
| P05 incluye name | se cumple | se cumple | Correcto |
| P05 incluye description | se cumple | se cumple | Correcto |
| P05 incluye price | se cumple | se cumple | Correcto |
| P05 incluye category | se cumple | se cumple | Correcto |
| P05 incluye stock | se cumple | se cumple | Correcto |
| P05 incluye availability | se cumple | se cumple | Correcto |
| Nombre de P01 | Teclado | Teclado | Correcto |
