# Library Management API

A simple **Library Management System Web API** built with **ASP.NET Core** and **Entity Framework Core**.  
This project demonstrates basic **CRUD operations**, proper **DTO usage**, and clean **API design**.

---

##  Features

- Create, read, update, and delete books
- Uses DTOs to separate API contracts from database entities
- RESTful API design
- Swagger UI for API testing
- Connects to SQL Server using Entity Framework Core

---

##  Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger

---

##  Database Connection

This project uses **SQL Server** with **Entity Framework Core**.

### 1️⃣ Configure Connection String

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}


