# Module 9: Audit & Error Logging for Student API

ASP.NET Core Web API configured with Serilog for structured console and daily rolling file logging (`logs/student-api-.txt`).

## Features
- **Serilog Configuration (`Program.cs`)**: Writes structured logs to Console and daily rolling files under `logs/student-api-.txt`.
- **Structured Logging (`StudentsController.cs`)**:
  - `LogInformation` with `{StudentId}` on successful student lookup.
  - `LogWarning` with `{StudentId}` when a student is not found (`404 Not Found`).
  - `LogError` with exception details when catching unexpected errors (also demonstrable via `GET /api/students/simulate-error`).

## Run
```bash
dotnet run
```
