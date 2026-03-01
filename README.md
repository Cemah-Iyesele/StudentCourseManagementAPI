# Student Course Management API

A RESTful API for managing students, courses and enrollments in a university setting.

Built with ASP.NET Core 8, SQL server, JWT Authentication, Serilog , AutoMapper

---

## Project Objective

The goal of this project is to build a scalable and maintainable backend system for managing students and courses within a university setting.

---

## Features

- Student CRUD (Create, Read, Update, Delete)
- Course CRUD (Create, Read, Update, Delete)
- Assign &  Remove courses to/from students
- View enrolled courses for a student
- JWT Authentication + Role-based authorization (Admin, Lecturer & Student)
- Input validation with FluentValidation
- Pagination on list endpoints
- Serilog logging (console + files)
- Global exception handling
- In-memory caching

---

## Architecture Overview

This project follows Clean Architecture principles:

- Controllers : Handle HTTP requests
- Services : Business logic layer
- Repositories : Data access layer
- DTOs : Data transfer objects
- Models : Database entities
- Middleware : Global exception handling
- Validators : Input validation with FluentValidation
- Mapping : AutoMapper profiles for mapping between entities and DTOs
- Authentication : JWT token generation and validation
- Logging : Serilog configuration for structured logging
- Caching : In-memory caching for frequently accessed data

This separation ensures scalability, maintainability, and testability.

---

## Tech Stack

- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core 8 
- SQL Server (LocalDB)
- Authentication: JWT Bearer
- Validation: FluentValidation
- Logging: Serilog
- Mapping: AutoMapper
- Documentation: Swagger UI

---

## Prerequisites

- .NET 8 SDK → [Download here](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Visual Studio 2022 or VS Code + C# Dev Kit extension
- SQL Server LocalDB (comes with Visual Studio) or SQL Server Express
- Postman or Swagger for testing

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/your-username/StudentCourseManagementAPI.git
cd StudentCourseManagementAPI
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Project

```bash
dotnet build
```

## Configuration

### appsettings.json

Open `appsettings.json` and update the following sections:

#### Connection String

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StudentCourseDB;Trusted_Connection=True;"
}
```
#### JWT Settings
```json
"Jwt": {
  "Key": "YourSuperSecretKeyForJWTTokenGeneration",
  "Issuer": "YourAppName",
  "Audience": "YourAppNameUsers",
  "ExpireMinutes": 15
  }
  ```

## Database Setup

### Create the Database And Apply  Database Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Creating the First Admin User
The API uses role-based authorization (`Admin` and `Student` roles). To register the first admin, call the register endpoint:

```http
POST /api/v1/auth/register
Content-Type: application/json

{
  "firstName": "Admin",
  "lastName": "User",
  "email": "admin@example.com",
  "password": "Admin@1234",
  "phoneNo": "08012345678",
  "role": "Admin"
}
```

## Running the API
```bash
dotnet run
```
The API will be available at `https://localhost:7151`.

## API Documentation
Swagger UI is available at `https://localhost:7151/swagger` for interactive API documentation and testing.

## Testing the API
Use Postman or Swagger UI to test the endpoints. Remember to include the JWT token in the `Authorization` header for protected routes.
```http
Authorization: Bearer {your_jwt_token}
```
## Logging
Serilog is configured to log to both the console and rolling log files in the `Logs` directory. Logs include information about API requests, responses, and any exceptions that occur.	

## Pagnation
The API supports pagination for list endpoints. You can specify the `pageNumber` and `pageSize` query parameters to control the pagination of results. For example:
```http
GET /api/v1/students?pageNumber=1&pageSize=10
```
