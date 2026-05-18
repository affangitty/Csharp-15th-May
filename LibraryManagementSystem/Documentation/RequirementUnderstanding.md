# Requirement Understanding

## What the system does

A console app for a small library. PostgreSQL stores the data. EF Core is used for database access.

The app handles:

- members and membership types (Basic, Premium, Student)
- books and physical copies (each copy has a copy code)
- borrowing and returns
- late fines in rupees
- simple reports

## Members

- add, list, search by phone or email
- change membership type
- deactivate or activate a member
- in the menu you find members by phone or email, not by internal id

## Books

- a book is the title (author, category, optional ISBN)
- a book copy is one physical unit with a unique copy code
- add categories, add books using category name, add copies using book title
- search by title, author, or category
- mark a copy damaged or unavailable using copy code

## Borrowing

A borrow is allowed only if:

- member is active
- member is under the loan limit for their type (Basic 2, Student 3, Premium 5)
- copy status is Available
- member unpaid fines are not above Rs 500
- member does not already have an active loan for the same book (any copy)

Due date is checkout date plus membership days (7, 10, or 15).

Borrow uses a database transaction: if anything fails, nothing is saved.

## Returns

- return using borrowing id or copy code
- press Enter at return time for current UTC, or type a full UTC datetime with Z
- copy goes back to Available
- if late, a fine row is created at Rs 10 per late day

Late day logic (`BorrowingRules.CalculateLateDays`): if return is after due, count calendar days between dates. If that is zero (same day but after due time), count as 1 day. Example: due 07:29:18, return 07:29:19 same day gives Rs 10.

## Fines

- view pending fines per member
- pay fines (oldest fine paid first)
- payment history
- menu option to compare app total with `calculate_member_fine` in PostgreSQL

## Reports

- books on loan, overdue books, members with fines, most borrowed books (EF queries)
- books available by category, member summary (PostgreSQL functions in Scripts/functions.sql)

## Code layout

```
MainMenu (Presentation)
    -> Services (rules and validation)
    -> Repositories (EF and raw SQL)
    -> PostgreSQL
```

Folders: Models, Interfaces, Repositories, Services, Exceptions, Presentation, Data.

## Assumptions

1. Due date = checkout + max days for membership type.
2. "Same book" means same BookId, not copy code.
3. Category, book title, and copy code lookups are case-insensitive where implemented.
4. Timestamps are stored as UTC.
5. "Membership status" in the brief means membership type plus active flag.

## Not included

- login or user roles
- reservations or renewals
- email or SMS

## Where things live in code

- entities: `src/ConsoleApp/Models/`
- rules: `Models/BorrowingRules.cs`
- borrow/return: `Services/BorrowingService.cs`, `Repositories/BorrowingRepository.cs`
- fines: `Services/FineService.cs`, `Repositories/FineRepository.cs`
- reports: `Services/ReportService.cs`, `Repositories/ReportRepository.cs`
- menu: `Presentation/MainMenu.cs`
- SQL functions: `Scripts/functions.sql`
- migration: `src/ConsoleApp/Migrations/20260515051747_InitialCreate.cs`
