# Library Management System

A web-based application built using .NET (C#) and SQL Server to manage books, members, and borrowing records for a small library.

## Features
- **CRUD Operations**: Manage Books, Members, and Transactions.
- **Database**: Relational SQL Server database design using Entity Framework Core.
- **Architecture**: Implements Repository Pattern and LINQ queries for searching and filtering.

## Setup
1. Update the database connection string in `appsettings.json`.
2. Run `dotnet ef database update` to apply migrations.
3. Run the application via `dotnet run` or using Visual Studio.
