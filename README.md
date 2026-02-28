# UserRolesManagement System (EMS)

An **ASP.NET Core Web API** built with **Layered Architecture**, **Entity Framework Core**, **JWT Authentication**, **Role-Based Authorization**, **BCrypt password hashing**, and **Serilog logging (Console, File, Seq)**.

This project demonstrates **industry-standard architecture and security practices**.

---

##  Features

- Clean **Layered Architecture**
- JWT Authentication
- Role-based authorization
- Password hashing using BCrypt
- EF Core with SQL Server
- Repository pattern
- Global exception handling middleware
- Centralized logging using Serilog
- Seq integration for structured logs
- Environment-based secret management

---


---

##  Layer Responsibilities

| Layer | Description |
|-----|-------------|
| API | HTTP endpoints, middleware, authentication |
| Services | Business rules and orchestration |
| DataAccess | Database access & repositories |
| Entities | Database models |
| DTOs | API contracts |
| Shared | Cross-cutting concerns |

---

##  Authentication & Authorization

- JWT Bearer authentication
- Roles stored in database
- Role-based access control using `[Authorize(Roles = "...")]`
- Secure password hashing with **BCrypt**

---

##  Database

- SQL Server 
- Entity Framework Core (Code-First)
- Migrations enabled

### Apply migrations
dotnet ef database update

##Run the Application

dotnet restore
dotnet run --project EMS.API