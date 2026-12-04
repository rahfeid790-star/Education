# Education API

A .NET Web API project for managing schools, students, teachers, and subjects using Entity Framework Core and FluentValidation.

## Features

- CRUD operations for **Schools**, **Students**, **Teachers**, and **Subjects**
- Database seeding via Entity Framework Core migrations (`InitialCreate`)
- Request DTO validation with **FluentValidation** and a global `ValidatorFilter`
- Interactive API testing with **Swagger**

## Getting Started

1. Update the database connection string in `appsettings.json` if needed.
2. Apply migrations to create the database:
   ```bash
   dotnet ef database update
3. Run the project:
dotnet run
4. Open Swagger in your browser to test the endpoints.