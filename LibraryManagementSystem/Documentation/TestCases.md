# Test Cases

Run the app from `LibraryManagementSystem/` after database setup, migrations, and `Scripts/functions.sql`.

Setup: database `community_library` exists, `dotnet ef database update` done, connection string correct.

## Members

| ID | Steps | Expected |
|----|-------|----------|
| M-01 | Menu 1, add member (Basic) | member in list |
| M-02 | Menu 1, search by phone | found |
| M-03 | Menu 1, search by email | found |
| M-04 | Menu 1, update type to Premium (1) using phone/email | limit becomes 5 books, 15 days |
| M-05 | Menu 1, deactivate using phone/email | borrow fails |
| M-06 | Menu 1, activate again | borrow works |

## Books

| ID | Steps | Expected |
|----|-------|----------|
| B-01 | Menu 2, add category Fiction | listed |
| B-02 | Menu 2, add book with category Fiction | book created |
| B-03 | Menu 2, add copy with title and code COPY-001 | copy Available |
| B-04 | Menu 2, search by title | matches |
| B-05 | Menu 2, mark copy Damaged (status 2) | not borrowable |
| B-06 | Menu 2, add book with bad category name | error |

## Borrowing

| ID | Steps | Expected |
|----|-------|----------|
| BR-01 | Basic member, borrow one copy | due about 7 days out |
| BR-02 | Basic with 2 loans, borrow third | rejected |
| BR-03 | Inactive member borrow | rejected |
| BR-04 | Second copy of same book while first loan active | rejected |
| BR-05 | Member with fines over 500 | rejected |
| BR-06 | Damaged copy | rejected |

## Transaction

| ID | Steps | Expected |
|----|-------|----------|
| T-01 | Valid borrow | borrowing Active, copy Borrowed in DB |

## Returns and fines

| ID | Steps | Expected |
|----|-------|----------|
| R-01 | Return with Enter at time prompt | Returned, no fine |
| R-02 | Return after due date (UTC with Z) | fine = late days x 10 |
| R-03 | Return 1 second after due same day | Rs 10 fine |
| R-04 | Menu 5 view pending fines | balance shown |
| R-05 | Menu 5 pay fine | amount_paid updated |
| R-06 | Return same loan twice | error |

## PostgreSQL functions

| ID | Steps | Expected |
|----|-------|----------|
| F-01 | Menu 5 option d with fines | matches DB function |
| F-02 | Menu 6 option 5 with category name | list from function |
| F-03 | Without functions.sql | function does not exist error |

## Reports

| ID | Steps | Expected |
|----|-------|----------|
| RP-01 | Menu 6 option 1 | active loans |
| RP-02 | Menu 6 option 2 | overdue |
| RP-03 | Menu 6 option 3 | members with fines |
| RP-04 | Menu 6 option 6 with member email | history |

## Input notes

| ID | Steps | Expected |
|----|-------|----------|
| E-01 | Return time only `08:28:00` | fails; use Enter or `2026-05-15T08:28:00Z` |
| E-02 | Wrong copy code | not found message |

## Setup checks

| ID | Steps | Expected |
|----|-------|----------|
| I-01 | dotnet ef database update | tables created |
| I-02 | psql -f Scripts/functions.sql | three functions created |
