# MiniFinTrack API

A personal finance REST API built with C# and ASP.NET Core as part of my hands-on backend development learning journey.

## Project Purpose

This project focuses on developing a strong understanding of C#, .NET, and backend development fundamentals through practical implementation and independent coding exercises.

It serves as a foundation for FinTrack, a future full-stack personal finance management application.

## Technologies

- C#
- .NET
- ASP.NET Core Web API
- REST API
- Git and GitHub
- curl for API testing

## Current Features

- Create transactions
- Retrieve all transactions
- Retrieve a transaction by ID
- Update existing transactions
- Delete transactions
- In-memory data storage
- Data Transfer Objects (DTOs)
- Dependency injection

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/transactions | Retrieve all transactions |
| GET | /api/transactions/{id} | Retrieve a specific transaction |
| POST | /api/transactions | Create a transaction |
| PUT | /api/transactions/{id} | Update a transaction |
| DELETE | /api/transactions/{id} | Delete a transaction |

## Running Locally

Run the following command from the project directory:

```bash
dotnet run
```

## Learning Progress

- [x] C# fundamentals
- [x] Object-oriented programming
- [x] ASP.NET Core fundamentals
- [x] Controllers and routing
- [x] Dependency injection
- [x] Data Transfer Objects
- [x] CRUD operations
- [x] Manual API testing with curl
- [ ] Entity Framework Core
- [ ] PostgreSQL integration
- [ ] Database migrations
- [ ] Automated testing

## Project Status

Actively under development. The repository will evolve as I explore additional backend development concepts and implement new features.