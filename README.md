# Online Learning Platform — Backend API

> ASP.NET Core 8 · Clean Architecture · EF Core · JWT · SQL Server

---

## Setup

### 1. Restore & Build
```bash
dotnet restore
dotnet build
```

### 2. Migrations
```bash
dotnet ef migrations add Init --project Persistence --startup-project API
dotnet ef database update --project Persistence --startup-project API
```

### 3. Run
```bash
dotnet run --project API
```
Swagger: `http://localhost:5000/swagger`

---

## Architecture

```
Domain        — Entities, Enums       (zero dependencies)
    ↑
Application   — DTOs, Interfaces,     (depends on Domain only)
                Services
    ↑
Persistence   — EF Core, Repos        (depends on Application + Domain)
    ↑
API           — Controllers, Program  (depends on all)
```

## Roles

| Role    | Permissions                                      |
|---------|--------------------------------------------------|
| Admin   | Everything                                       |
| Teacher | Create/manage own courses, lessons, assignments  |
| Student | Enroll, view content, submit assignments         |
