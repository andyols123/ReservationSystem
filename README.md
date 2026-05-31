# Event Reservation System

A lightweight, high-performance web application built with **ASP.NET Core MVC**,  **Entity Framework Core**, **.NET** and **C#** using an internal **SQLite** database database provider. The system provides an end-to-end flow for browsing upcoming events, validating ticket availability, and completing multi-seat reservations.

Developed with a strong emphasis on clean architecture, optimized database tracking, and structured system logging.

---

## How to Run

The application has been designed to be 100% portable. You **do not need** to install or configure any external database engines (like SQL Server or PostgreSQL) to test it.

### Prerequisites
* **SDK**: .NET 9.0 SDK
* **IDE**: Visual Studio 2022 (with the ASP.NET and web development workload) or VS Code.

### Installation & Execution
1. Clone the repository:
2. Run the Application - Press F5 or click the green Start button to compile

## Key Features

* **Complete MVC Flow:** Full implementation of the Model-View-Controller pattern providing a seamless user experience from browsing events to generating digital reservation tickets.
* **Optimized EF Core Tracking:** Strategic utilization of `.AsNoTracking()` during heavy read/validation cycles to minimize memory overhead and completely prevent database context collisions.
* **Serverless Portability (SQLite):** Built with zero external database dependencies. The entire SQL engine is encapsulated within the decoupled NuGet packages, enabling immediate local file execution.
* **Production-Grade Structured Logging:** Implements semantic argument passing via `ILogger` within the support ticket subsystem, showcasing modern logging standards ready for enterprise APM tools (e.g., Serilog, Application Insights).
* **Robust Server-Side Security:** Robust request lifecycle security achieved through explicit `[ValidateAntiForgeryToken]` token validation coupled with strict dynamic `DataAnnotations` model validation.

## Project structure
```text
ReservationSystem/
├── Controllers/       # Core application routing logic (HomeController)
├── Data/              # ApplicationDbContext configuration
├── Migrations/        # Entity Framework schema evolution history scripts
├── Models/            # Domain entities (Event, Reservation, SupportRequest)
├── Views/             # Razor template responsive interface components
├── wwwroot/           # Static front-end web assets (CSS/JS)
├── app.db             # Bundled standalone SQLite target database
└── Program.cs         # Application boostrapper and dependency container
```
