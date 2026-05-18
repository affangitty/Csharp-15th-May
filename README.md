# Community Library

.NET 8 console app with EF Core and PostgreSQL. Manages members, books, copies, borrowing, returns, fines (Rs 10 per late day), and reports.

All project files are under `LibraryManagementSystem/`.

## Folder layout

```
LibraryManagementSystem/
  src/ConsoleApp/          application code
  src/ConsoleApp/Migrations/
  Migrations/              copy of migration files for submission
  Documentation/
  ERDiagram/
  Scripts/                 schema.sql, functions.sql, seed.sql
  Demo/
```

Code folders inside `src/ConsoleApp/`:

- `Models/` - entities and BorrowingRules
- `Interfaces/` - service and repository interfaces
- `Repositories/` - database access
- `Services/` - business logic
- `Exceptions/` - LibraryValidationException
- `Presentation/` - MainMenu
- `Data/` - LibraryDbContext

## Setup

Need .NET 8 SDK and PostgreSQL.

### 1. Connection string

Edit `LibraryManagementSystem/src/ConsoleApp/appsettings.json`:

```json
"ConnectionStrings": {
  "Library": "Host=localhost;Port=5432;Database=community_library;Username=postgres;Password=YOUR_PASSWORD"
}
```

### 2. Create database

```bash
psql -U postgres -h localhost -c "CREATE DATABASE community_library;"
```

### 3. Run migrations

From repo root:

```bash
cd LibraryManagementSystem
dotnet tool restore
dotnet ef database update --project src/ConsoleApp/ConsoleApp.csproj --startup-project src/ConsoleApp/ConsoleApp.csproj
```

Only one migration: `20260515051747_InitialCreate`.

Check:

```bash
dotnet ef migrations list --project src/ConsoleApp/ConsoleApp.csproj
```

### 4. PostgreSQL functions

Migrations do not create these. Run once:

```bash
psql -U postgres -h localhost -d community_library -f Scripts/functions.sql
```

### 5. Optional seed data

```bash
psql -U postgres -h localhost -d community_library -f Scripts/seed.sql
```

### 6. Run

```bash
dotnet run --project src/ConsoleApp/ConsoleApp.csproj
```

## Console inputs

You can use phone or email for members instead of copying GUIDs.

| What | Enter |
|------|-------|
| Member | phone or email |
| Add book | category name (add category first) |
| Add copy | book title, optional author if titles duplicate |
| Borrow | member phone/email + copy code |
| Return | borrowing id or copy code |
| Return time | Enter for now, or full UTC like `2026-05-15T08:28:00Z` |
| Copy status | copy code |

Membership type: 0 Basic, 1 Premium, 2 Student.

Copy status: 0 Available, 1 Borrowed, 2 Damaged, 3 Unavailable.

## Menu

1. Member Management  
2. Book Management  
3. Borrow Book  
4. Return Book  
5. Fine Management  
6. Reports  
7. Exit  

Reports: currently borrowed, overdue, pending fines, most borrowed, books by category (DB function), member history, member summary (DB function).

## Borrowing limits

| Type | Max books | Days |
|------|-----------|------|
| Basic | 2 | 7 |
| Student | 3 | 10 |
| Premium | 5 | 15 |

Borrow blocked if unpaid fines are above Rs 500. Late fine is Rs 10 per late day (same calendar day still counts as 1 day).

## Common errors

- `database does not exist` - create the database (step 2)
- `password authentication failed` - fix appsettings.json
- `function ... does not exist` - run Scripts/functions.sql
- return time `08:28:00` only - use Enter or full UTC with Z
- lots of EF SQL in console - add Logging section in appsettings to set Microsoft.EntityFrameworkCore to Warning

## Other docs

- `LibraryManagementSystem/Documentation/RequirementUnderstanding.md`
- `LibraryManagementSystem/Documentation/DatabaseDesign.md`
- `LibraryManagementSystem/Documentation/TestCases.md`
- `LibraryManagementSystem/ERDiagram/er-diagram.txt`
