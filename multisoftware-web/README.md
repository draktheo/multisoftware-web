# MultiSoftware Web — ASP.NET Core Enterprise App

A full **ASP.NET Core MVC (.NET 8)** web application for a fictional software company,
built with C# and integrated with **Azure** cloud services. It features a public site,
role-based authentication, a media-management module backed by cloud storage, and a
small REST API.

## Features

- **Public website** — Home, Services, Contact, Privacy pages (Razor views + shared layout).
- **Authentication** with **Microsoft Entra ID (Azure AD)** via OpenID Connect; users
  sign in as **Admin** or **Employee**, with role stored in session.
- **Role-based authorization** — Admin dashboard, Employee tools, and Admin-only media upload.
- **Media management** — upload images/videos to **Azure Blob Storage**, with file
  metadata persisted in **SQL Server via Entity Framework Core**; gallery / uploads listing.
- **REST API**
  - `GET /api/media` — returns the stored media as JSON.
  - `GET /api/status` — health check reporting SQL and Blob Storage connectivity.

## Tech stack

- **C# / .NET 8**, ASP.NET Core **MVC** + Razor views
- **Entity Framework Core** + **SQL Server** (`AppDbContext`, `DbSet<MediaFile>`)
- **Azure Blob Storage** (`Azure.Storage.Blobs`)
- **Microsoft Entra ID** authentication (`Microsoft.Identity.Web`, OpenID Connect)
- **Dependency Injection**, **async/await**, session, middleware pipeline

## Project structure

```
Controllers/   HomeController, AccountController, DashboardController,
               EmployeeController, MediaController, ApiMediaController, ApiStatusController
Data/          AppDbContext.cs        (EF Core database context)
Models/        MediaFile.cs           (entity), ErrorViewModel.cs
Views/         Razor views (.cshtml) per controller + shared _Layout
Program.cs     App startup, DI registration, middleware pipeline
appsettings.json  Configuration (secrets replaced with placeholders)
```

## Configuration (before running)

Secrets are **not** committed. Fill in your own values in `appsettings.json`
(or better, use **User Secrets** / environment variables):

- `AzureStorage:ConnectionString` — your Azure Storage connection string
- `ConnectionStrings:DefaultConnection` — your SQL Server connection string
- `AzureAd:TenantId` / `ClientId` / `Domain` — your Entra ID app registration

## Run

```bash
dotnet restore
dotnet ef database update      # apply EF Core schema (if migrations are added)
dotnet run
```

Then open the shown localhost URL.

## Notes
Build output (`bin/`, `obj/`, `.vs/`) and user-specific files are excluded via `.gitignore`.
