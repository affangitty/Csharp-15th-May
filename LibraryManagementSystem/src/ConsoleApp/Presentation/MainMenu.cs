using ConsoleApp.Exceptions;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleApp.Presentation;

public sealed class MainMenu
{
    private readonly IServiceScopeFactory _scopeFactory;

    public MainMenu(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            Console.WriteLine();
            Console.WriteLine("=== Community Library ===");
            Console.WriteLine("1. Member Management");
            Console.WriteLine("2. Book Management");
            Console.WriteLine("3. Borrow Book");
            Console.WriteLine("4. Return Book");
            Console.WriteLine("5. Fine Management");
            Console.WriteLine("6. Reports");
            Console.WriteLine("7. Exit");
            Console.Write("Choose: ");

            var choice = Console.ReadLine()?.Trim();
            try
            {
                switch (choice)
                {
                    case "1":
                        await MembersAsync(ct);
                        break;
                    case "2":
                        await BooksAsync(ct);
                        break;
                    case "3":
                        await BorrowAsync(ct);
                        break;
                    case "4":
                        await ReturnAsync(ct);
                        break;
                    case "5":
                        await FinesAsync(ct);
                        break;
                    case "6":
                        await ReportsAsync(ct);
                        break;
                    case "7":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (LibraryValidationException ex)
            {
                Console.WriteLine($"Validation: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input format.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private async Task MembersAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var svc = scope.ServiceProvider.GetRequiredService<IMemberService>();

        Console.WriteLine("-- Member Management --");
        Console.WriteLine("a) Add member");
        Console.WriteLine("b) View all members");
        Console.WriteLine("c) Search by phone/email fragment");
        Console.WriteLine("d) Update membership type");
        Console.WriteLine("e) Deactivate member");
        Console.WriteLine("f) Activate member");
        Console.Write("Choose: ");
        var sub = Console.ReadLine()?.Trim().ToLowerInvariant();

        switch (sub)
        {
            case "a":
            {
                Console.Write("Full name: ");
                var name = Console.ReadLine() ?? "";
                Console.Write("Phone: ");
                var phone = Console.ReadLine() ?? "";
                Console.Write("Email: ");
                var email = Console.ReadLine() ?? "";
                Console.WriteLine("Membership type: 0 Basic, 1 Premium, 2 Student");
                var type = (MembershipType)ReadInt();
                var m = await svc.AddMemberAsync(name, phone, email, type, ct);
                Console.WriteLine($"Created member {m.Id}");
                break;
            }
            case "b":
            {
                var list = await svc.GetAllMembersAsync(ct);
                foreach (var m in list)
                {
                    Console.WriteLine(
                        $"{m.Id} | {m.FullName} | {m.Phone} | {m.Email} | {m.MembershipType} | Active={m.IsActive}");
                }

                break;
            }
            case "c":
            {
                Console.Write("Phone/email fragment: ");
                var q = Console.ReadLine() ?? "";
                var list = await svc.SearchMembersAsync(q, ct);
                foreach (var m in list)
                {
                    Console.WriteLine(
                        $"{m.Id} | {m.FullName} | {m.Phone} | {m.Email} | {m.MembershipType} | Active={m.IsActive}");
                }

                break;
            }
            case "d":
            {
                var member = await ReadMemberAsync(svc, ct);
                Console.WriteLine("New membership type: 0 Basic, 1 Premium, 2 Student");
                var type = (MembershipType)ReadInt();
                await svc.UpdateMembershipTypeAsync(member.Id, type, ct);
                Console.WriteLine($"Updated membership for {member.FullName}.");
                break;
            }
            case "e":
            {
                var member = await ReadMemberAsync(svc, ct);
                await svc.DeactivateMemberAsync(member.Id, ct);
                Console.WriteLine($"Deactivated {member.FullName}.");
                break;
            }
            case "f":
            {
                var member = await ReadMemberAsync(svc, ct);
                await svc.ActivateMemberAsync(member.Id, ct);
                Console.WriteLine($"Activated {member.FullName}.");
                break;
            }
            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }

    private async Task BooksAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var svc = scope.ServiceProvider.GetRequiredService<IBookCatalogService>();

        Console.WriteLine("-- Book Management --");
        Console.WriteLine("a) Add category");
        Console.WriteLine("b) List categories");
        Console.WriteLine("c) Add book");
        Console.WriteLine("d) Add book copy");
        Console.WriteLine("e) Search books");
        Console.WriteLine("f) View available books (counts)");
        Console.WriteLine("g) Update copy status (Available/Borrowed/Damaged/Unavailable)");
        Console.Write("Choose: ");
        var sub = Console.ReadLine()?.Trim().ToLowerInvariant();

        switch (sub)
        {
            case "a":
            {
                Console.Write("Category name: ");
                var name = Console.ReadLine() ?? "";
                Console.Write("Description (optional): ");
                var desc = Console.ReadLine();
                var c = await svc.AddCategoryAsync(name, desc, ct);
                Console.WriteLine($"Created category {c.Id}");
                break;
            }
            case "b":
            {
                var cats = await svc.GetCategoriesAsync(ct);
                foreach (var c in cats)
                {
                    Console.WriteLine($"{c.Id} | {c.Name} | {c.Description}");
                }

                break;
            }
            case "c":
            {
                Console.Write("Title: ");
                var title = Console.ReadLine() ?? "";
                Console.Write("Author: ");
                var author = Console.ReadLine() ?? "";
                Console.Write("ISBN (optional): ");
                var isbn = Console.ReadLine();
                Console.Write("Category name: ");
                var categoryName = Console.ReadLine() ?? "";
                var b = await svc.AddBookAsync(title, author, isbn, categoryName, ct);
                Console.WriteLine($"Created book {b.Id}");
                break;
            }
            case "d":
            {
                Console.Write("Book title: ");
                var bookTitle = Console.ReadLine() ?? "";
                Console.Write("Author (optional, if several books share this title): ");
                var bookAuthor = Console.ReadLine();
                var authorFilter = string.IsNullOrWhiteSpace(bookAuthor) ? null : bookAuthor;
                Console.Write("Copy code: ");
                var code = Console.ReadLine() ?? "";
                var copy = await svc.AddBookCopyAsync(bookTitle, code, authorFilter, ct);
                Console.WriteLine($"Created copy {copy.CopyCode} (id {copy.Id})");
                break;
            }
            case "e":
            {
                Console.Write("Title contains (optional): ");
                var t = Console.ReadLine();
                Console.Write("Author contains (optional): ");
                var a = Console.ReadLine();
                Console.Write("Category name contains (optional): ");
                var c = Console.ReadLine();
                var books = await svc.SearchBooksAsync(t, a, c, ct);
                foreach (var b in books)
                {
                    Console.WriteLine($"{b.Id} | {b.Title} | {b.Author} | {b.Category.Name}");
                }

                break;
            }
            case "f":
            {
                var rows = await svc.GetBooksWithAvailableCopyCountsAsync(ct);
                foreach (var (b, n) in rows)
                {
                    Console.WriteLine($"{b.Id} | {b.Title} | available copies: {n}");
                }

                break;
            }
            case "g":
            {
                Console.Write("Copy code: ");
                var copyCode = Console.ReadLine() ?? "";
                Console.WriteLine("Status: 0 Available, 1 Borrowed, 2 Damaged, 3 Unavailable");
                var st = (BookCopyStatus)ReadInt();
                await svc.SetCopyStatusAsync(copyCode, st, ct);
                Console.WriteLine("Updated.");
                break;
            }
            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }

    private async Task BorrowAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var members = scope.ServiceProvider.GetRequiredService<IMemberService>();
        var catalog = scope.ServiceProvider.GetRequiredService<IBookCatalogService>();
        var borrowing = scope.ServiceProvider.GetRequiredService<IBorrowingService>();
        var member = await ReadMemberAsync(members, ct);
        Console.Write("Copy code: ");
        var copyCode = Console.ReadLine() ?? "";
        var copy = await catalog.ResolveCopyAsync(copyCode, ct);
        Console.WriteLine($"Copy: {copy.CopyCode} — {copy.Book.Title} by {copy.Book.Author} ({copy.Status})");
        var b = await borrowing.BorrowAsync(member.Id, copy.Id, ct);
        Console.WriteLine(
            $"Borrowed. BorrowingId={b.Id}, due {b.DueUtc:u} (UTC). Max days enforced via membership rules.");
    }

    private async Task ReturnAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var borrowing = scope.ServiceProvider.GetRequiredService<IBorrowingService>();
        Console.Write("Borrowing id or copy code: ");
        var input = Console.ReadLine() ?? "";
        var loan = await borrowing.ResolveBorrowingForReturnAsync(input, ct);
        Console.WriteLine(
            $"Returning: {loan.Book.Title} | copy {loan.BookCopy.CopyCode} | member {loan.Member.FullName} | due {loan.DueUtc:u}");
        Console.Write("Return time UTC (just press Enter for current time): ");
        var s = Console.ReadLine();
        DateTime? at = string.IsNullOrWhiteSpace(s) ? null : DateTime.Parse(s, null, System.Globalization.DateTimeStyles.AdjustToUniversal);
        var b = await borrowing.ReturnAsync(loan.Id, at, ct);
        Console.WriteLine($"Returned at {b.ReturnedUtc:u}. Status={b.Status}.");
    }

    private async Task FinesAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var members = scope.ServiceProvider.GetRequiredService<IMemberService>();
        var fines = scope.ServiceProvider.GetRequiredService<IFineService>();

        Console.WriteLine("-- Fine Management --");
        Console.WriteLine("a) View pending fines");
        Console.WriteLine("b) Pay fine");
        Console.WriteLine("c) Fine payment history");
        Console.WriteLine("d) Compare unpaid total: app vs DB function calculate_member_fine");
        Console.Write("Choose: ");
        var sub = Console.ReadLine()?.Trim().ToLowerInvariant();
        var member = await ReadMemberAsync(members, ct);
        var memberId = member.Id;

        switch (sub)
        {
            case "a":
            {
                var list = await fines.GetPendingFinesAsync(memberId, ct);
                foreach (var f in list)
                {
                    Console.WriteLine(
                        $"{f.Id} | borrowing {f.BorrowingId} | amount ₹{f.Amount:N2} | paid ₹{f.AmountPaid:N2} | balance ₹{(f.Amount - f.AmountPaid):N2}");
                }

                break;
            }
            case "b":
            {
                Console.Write("Payment amount ₹: ");
                var amt = ReadDecimal();
                await fines.PayFineAsync(memberId, amt, ct);
                Console.WriteLine("Payment recorded.");
                break;
            }
            case "c":
            {
                var hist = await fines.GetFinePaymentHistoryAsync(memberId, ct);
                foreach (var p in hist)
                {
                    Console.WriteLine($"{p.PaidAtUtc:u} | fine {p.FineId} | ₹{p.Amount:N2}");
                }

                break;
            }
            case "d":
            {
                var app = await fines.GetUnpaidFineTotalAsync(memberId, ct);
                var db = await fines.GetUnpaidFineTotalFromDatabaseFunctionAsync(memberId, ct);
                Console.WriteLine($"App sum: ₹{app:N2}");
                Console.WriteLine($"DB function: ₹{db:N2}");
                break;
            }
            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }

    private async Task ReportsAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var members = scope.ServiceProvider.GetRequiredService<IMemberService>();
        var reports = scope.ServiceProvider.GetRequiredService<IReportService>();

        Console.WriteLine("-- Reports --");
        Console.WriteLine("1) Books currently borrowed");
        Console.WriteLine("2) Overdue books");
        Console.WriteLine("3) Members with pending fines");
        Console.WriteLine("4) Most borrowed books");
        Console.WriteLine("5) Available books by category (DB function)");
        Console.WriteLine("6) Member borrowing history");
        Console.WriteLine("7) Member borrowing summary (DB function)");
        Console.Write("Choose: ");
        var sub = Console.ReadLine()?.Trim();

        switch (sub)
        {
            case "1":
            {
                var rows = await reports.GetCurrentlyBorrowedAsync(ct);
                foreach (var r in rows)
                {
                    Console.WriteLine(
                        $"{r.BorrowingId} | {r.MemberName} | {r.BookTitle} | {r.CopyCode} | due {r.DueUtc:u}");
                }

                break;
            }
            case "2":
            {
                var rows = await reports.GetOverdueBooksAsync(ct);
                foreach (var r in rows)
                {
                    Console.WriteLine(
                        $"{r.BorrowingId} | {r.MemberName} | {r.BookTitle} | due {r.DueUtc:u} | ~late-days(if returned now)={r.DaysOverdue}");
                }

                break;
            }
            case "3":
            {
                var rows = await reports.GetMembersWithPendingFinesAsync(ct);
                foreach (var r in rows)
                {
                    Console.WriteLine($"{r.MemberId} | {r.MemberName} | unpaid ₹{r.UnpaidTotal:N2}");
                }

                break;
            }
            case "4":
            {
                var rows = await reports.GetMostBorrowedBooksAsync(10, ct);
                foreach (var r in rows)
                {
                    Console.WriteLine($"{r.BookId} | {r.Title} | {r.Author} | borrow events: {r.TimesBorrowed}");
                }

                break;
            }
            case "5":
            {
                Console.Write("Category name: ");
                var categoryName = Console.ReadLine() ?? "";
                var rows = await reports.GetAvailableBooksByCategoryFromDbFunctionAsync(categoryName, ct);
                foreach (var r in rows)
                {
                    Console.WriteLine($"{r.BookId} | {r.Title} | {r.Author} | available copies: {r.AvailableCopyCount}");
                }

                break;
            }
            case "6":
            {
                var member = await ReadMemberAsync(members, ct);
                var rows = await reports.GetMemberBorrowingHistoryAsync(member.Id, ct);
                foreach (var r in rows)
                {
                    Console.WriteLine(
                        $"{r.BorrowingId} | {r.BookTitle} | {r.CopyCode} | {r.Status} | out {r.CheckoutUtc:u} | due {r.DueUtc:u} | ret {r.ReturnedUtc:u}");
                }

                break;
            }
            case "7":
            {
                var member = await ReadMemberAsync(members, ct);
                var row = await reports.GetMemberBorrowingSummaryFromDbFunctionAsync(member.Id, ct);
                if (row is null)
                {
                    Console.WriteLine("No summary returned.");
                }
                else
                {
                    Console.WriteLine(
                        $"Active={row.ActiveBorrowings}, Returned={row.ReturnedBorrowings}, Unpaid fine ₹{row.TotalUnpaidFine:N2}");
                }

                break;
            }
            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }

    private static async Task<Member> ReadMemberAsync(IMemberService members, CancellationToken ct)
    {
        Console.Write("Member phone or email: ");
        var input = Console.ReadLine() ?? "";
        var member = await members.ResolveMemberAsync(input, ct);
        Console.WriteLine(
            $"Found: {member.FullName} | {member.Phone} | {member.Email} | {member.MembershipType} | Active={member.IsActive}");
        return member;
    }

    private static Guid ReadGuid(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine()?.Trim();
        return Guid.Parse(s ?? throw new LibraryValidationException("Guid required."));
    }

    private static int ReadInt()
    {
        var s = Console.ReadLine()?.Trim();
        return int.Parse(s ?? "0");
    }

    private static decimal ReadDecimal()
    {
        var s = Console.ReadLine()?.Trim();
        return decimal.Parse(s ?? "0", System.Globalization.CultureInfo.InvariantCulture);
    }
}
