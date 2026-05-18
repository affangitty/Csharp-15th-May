# Database Design

## Entities

- Member has a membership type and active flag
- Book belongs to one BookCategory
- Book has many BookCopies
- Borrowing links Member to BookCopy for a period
- Fine is created on late return (one per borrowing)
- FinePayment records money paid against a fine

## Tables (PostgreSQL, snake_case)

### book_categories

- id (uuid, PK)
- name (text, unique)
- description (text, optional)

### members

- id (uuid, PK)
- full_name, phone, email (email unique)
- membership_type (smallint: 0 Basic, 1 Premium, 2 Student)
- is_active (boolean)
- created_at_utc (timestamptz)

### books

- id (uuid, PK)
- title, author, isbn (optional)
- category_id (FK to book_categories)
- created_at_utc

### book_copies

- id (uuid, PK)
- book_id (FK, cascade delete)
- copy_code (text, unique)
- status (smallint: 0 Available, 1 Borrowed, 2 Damaged, 3 Unavailable)

### borrowings

- id (uuid, PK)
- member_id, book_copy_id, book_id (book_id duplicated for rules and reports)
- checkout_utc, due_utc, returned_utc
- status (0 Active, 1 Returned)

Indexes on member_id + status, book_id + member_id + status, due_utc.

### fines

- id (uuid, PK)
- member_id, borrowing_id (borrowing_id unique)
- amount, amount_paid
- created_at_utc

### fine_payments

- id (uuid, PK)
- fine_id, member_id
- amount, paid_at_utc

## Relationships

- category 1 to many books
- book 1 to many copies
- member 1 to many borrowings and fines
- borrowing 0 or 1 fine

## C# models

Member, BookCategory, Book, BookCopy, Borrowing, Fine, FinePayment in namespace `ConsoleApp.Models`.

## PostgreSQL functions (Scripts/functions.sql)

These are not created by EF migrations. Run the script manually.


| Function                                     | What it does                               |
| -------------------------------------------- | ------------------------------------------ |
| calculate_member_fine(member_id)             | sum of amount minus amount_paid for member |
| get_available_books_by_category(category_id) | books with available copies in category    |
| get_member_borrowing_summary(member_id)      | active count, returned count, unpaid fine  |


Called from FineRepository and ReportRepository.

## Migrations

Single migration: `20260515051747_InitialCreate`

- source: `src/ConsoleApp/Migrations/`

Apply:

```bash
cd LibraryManagementSystem
dotnet ef database update --project src/ConsoleApp/ConsoleApp.csproj
```

## SQL scripts

- schema.sql - table definitions (optional if you use migrations only)
- functions.sql - required for some reports and fine check
- seed.sql - sample categories, members, books

