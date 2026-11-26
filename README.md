# ASP.NET Core E-Commerce & Catalog

A full-stack e-commerce and product catalog application built with ASP.NET Core MVC, C#, EF Core, and SQL Server.

This project was built as a practical .NET training project focused on real CRUD workflows, database integration, and user session handling.

## Features

- Category management with create, read, update, and delete operations.
- Product catalog management connected to categories.
- SQL Server database integration using Entity Framework Core Code-First.
- User registration and login flow with session-based control.
- Razor Views for server-rendered pages and forms.
- Structured MVC project layout for maintainable development.

## Tech Stack

- ASP.NET Core MVC
- C#
- .NET 9.0
- Entity Framework Core
- SQL Server
- Razor Views
- HTML, CSS, Bootstrap

## Project Structure

```text
DotNet-Project/
  DotNet-Project.sln
  DotNet-Project/
```

The main application code is inside the nested `DotNet-Project/DotNet-Project` folder.

## Getting Started

### Prerequisites

- .NET SDK
- SQL Server
- Visual Studio or VS Code

### Run Locally

1. Clone the repository.
2. Open `DotNet-Project/DotNet-Project.sln` in Visual Studio.
3. Update the SQL Server connection string in the application settings.
4. Apply the database migrations if needed.
5. Run the project from Visual Studio or with the .NET CLI.

```bash
dotnet run --project DotNet-Project/DotNet-Project
```

## Author

Mostafa Awaga — Full Stack .NET Developer
