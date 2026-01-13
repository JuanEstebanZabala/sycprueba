# sycprueba API

API REST desarrollada en **ASP.NET Core** para la gestión de productos y categorías, utilizando **Oracle Database** y **ADO.NET**.  
Incluye validaciones de negocio, manejo de errores y respuestas HTTP adecuadas para su consumo desde aplicaciones frontend (React, Web Forms, etc.).

---

## 🚀 Tecnologías utilizadas

- ASP.NET Core Web API
- Oracle Database
- Oracle.ManagedDataAccess
- ADO.NET
- C#
- JSON
- HTTP REST

---

📌 Endpoints disponibles

GET  /api/Categories

[
   {
      "categoryId":1,
      "name":"Electrónica"
   }
]

GET /api/Products
[
 {
      "productId":8,
      "name":"balón de fútbol",
      "price":150000,
      "categoryId":4,
      "categoryName":"Deportes"
   },
   {
      "productId":9,
      "name":"teléfono celular samsung",
      "price":2800000,
      "categoryId":1,
      "categoryName":"Electrónica"
   }
 ]

POST /api/Products

{
  "productId": 0,
  "name": "string",
  "price": 0,
  "categoryId": 0,
  "categoryName": "string"
}

GET /api/Products/{id}

{
   "productId":6,
   "name":"microondas",
   "price":153900,
   "categoryId":1,
   "categoryName":"Electrónica"
}

PUT /api/Products/{id}
{
  "name": "string",
  "price": 0,
  "categoryId": 0
}

DELETE /api/Products/{id}


Las validaciones se realizan en el backend, garantizando integridad de datos:

Nombre obligatorio

Nombre único (no se permiten duplicados)

Precio:

Entero

Mínimo: 100

Máximo: 10.000.000

Categoría válida
