# Car Mechanic Work Tracker

This project is an administration system for a car repair shop, designed to keep track of customers and their associated jobs. The system provides full CRUD operations, estimates work hours, and includes an interactive calendar to support the daily operations of the workshop.

## Technologies
- **Backend:** ASP.NET Core Web API (.NET 10)
- **Frontend:** Blazor WebAssembly Standalone App (.NET 10)
- **Database:** SQLite (Entity Framework Core)
- **Tests:** xUnit, NSubstitute, Microsoft.Data.Sqlite (in-memory database)
- **Other:** Bootstrap (UI), Swagger/OpenAPI (API testing)

## Project Structure
- `AutoSzerelo.Server` – The Web API, business logic, and database management.
- `AutoSzerelo.Client` – The Blazor client, which provides the admin interface.
- `AutoSzerelo.Shared` – Shared models (Customer, Job) and validation rules.
- `AutoSzerelo.Tests` – Unit tests for services and controllers.

## Key Features
- **Customer Management:** Create, list, edit, and delete customers (with deletion protection if the customer has associated jobs). Email addresses are enforced to be unique (no two customers can have the same email).
- **Job Management:** Create, edit, delete jobs, and change status (forward only: Submitted -> In Progress -> Completed). When creating a job, the customer dropdown displays both the customer's name and email address, making it easy to distinguish between customers with the same name.
- **Work Hour Estimation:** Estimation is based on the formula provided in the task description (category * age * severity * workload).
- **Live Cost Calculation:** Based on estimated hours and severity, an hourly rate (1500/1750/2000 HUF) is calculated and updated live on the forms.
- **Calendar:** A weekly view calendar that displays jobs according to the actual schedule (8:00-16:00, excluding weekends).
- **Dashboard:** Statistics (customers, active jobs, expected and actual revenue) with monthly/yearly filtering.
- **Search:** The job list can be filtered by license plate (case-insensitive and ignoring hyphens/spaces) and by customer name. The customer list can be filtered by name.

## Running the Application
The project consists of two separate processes (client and server) that need to be started simultaneously.

1. Open the solution in Visual Studio or Rider.
2. Set both the `AutoSzerelo.Server` and `AutoSzerelo.Client` projects as startup projects (in Rider, use the "Run Multiple Projects" / Multi-Launch feature).
3. Start both projects.
4. Open the client address in your browser: `http://localhost:5000`.
5. The API runs in the background on `http://localhost:8001`, and communication is handled via CORS.

## Running Tests
Tests can be run from Rider or from the terminal:
```bash
dotnet test

```
## Author
András Gergő Székely