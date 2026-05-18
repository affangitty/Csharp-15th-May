using ConsoleApp.Data;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp.Repositories;

public sealed class ReportRepository : IReportRepository
{
    private readonly LibraryDbContext _db;

    public ReportRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ActiveBorrowingRow>> GetCurrentlyBorrowedAsync(CancellationToken ct = default)
    {
        var rows = await _db.Borrowings
            .AsNoTracking()
            .Where(b => b.Status == BorrowingStatus.Active)
            .OrderBy(b => b.DueUtc)
            .Select(b => new ActiveBorrowingRow(
                b.Id,
                b.Member.FullName,
                b.Book.Title,
                b.BookCopy.CopyCode,
                b.DueUtc))
            .ToListAsync(ct);

        return rows;
    }

    public async Task<IReadOnlyList<OverdueRow>> GetOverdueBooksAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var rows = await _db.Borrowings
            .AsNoTracking()
            .Where(b => b.Status == BorrowingStatus.Active && b.DueUtc < now)
            .OrderBy(b => b.DueUtc)
            .Select(b => new { b.Id, MemberName = b.Member.FullName, BookTitle = b.Book.Title, b.DueUtc })
            .ToListAsync(ct);

        return rows
            .Select(b => new OverdueRow(
                b.Id,
                b.MemberName,
                b.BookTitle,
                b.DueUtc,
                BorrowingRules.CalculateLateDays(now, b.DueUtc)))
            .ToList();
    }

    public async Task<IReadOnlyList<MemberFineRow>> GetMembersWithPendingFinesAsync(CancellationToken ct = default)
    {
        var rows = await _db.Members
            .AsNoTracking()
            .Where(m => m.Fines.Any(f => f.Amount > f.AmountPaid))
            .Select(m => new
            {
                m.Id,
                m.FullName,
                UnpaidTotal = m.Fines.Sum(f => f.Amount - f.AmountPaid)
            })
            .OrderByDescending(x => x.UnpaidTotal)
            .Select(x => new MemberFineRow(x.Id, x.FullName, x.UnpaidTotal))
            .ToListAsync(ct);

        return rows;
    }

    public async Task<IReadOnlyList<MostBorrowedRow>> GetMostBorrowedBooksAsync(int top, CancellationToken ct = default)
    {
        var aggregated = await _db.Borrowings
            .AsNoTracking()
            .GroupBy(b => b.BookId)
            .Select(g => new { BookId = g.Key, TimesBorrowed = g.Count() })
            .OrderByDescending(x => x.TimesBorrowed)
            .Take(top)
            .ToListAsync(ct);

        var ids = aggregated.Select(x => x.BookId).ToList();
        var books = await _db.Books.AsNoTracking()
            .Where(b => ids.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, ct);

        return aggregated
            .Select(x =>
            {
                var b = books[x.BookId];
                return new MostBorrowedRow(b.Id, b.Title, b.Author, x.TimesBorrowed);
            })
            .ToList();
    }

    public async Task<IReadOnlyList<AvailableBookByCategoryRow>> GetAvailableBooksByCategoryFromDbFunctionAsync(
        Guid categoryId,
        CancellationToken ct = default)
    {
        await _db.Database.OpenConnectionAsync(ct);
        try
        {
            await using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText =
                "SELECT book_id, title, author, available_copy_count FROM get_available_books_by_category(@p_category_id)";

            var p = command.CreateParameter();
            p.ParameterName = "p_category_id";
            p.Value = categoryId;
            command.Parameters.Add(p);

            var list = new List<AvailableBookByCategoryRow>();
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new AvailableBookByCategoryRow(
                    reader.GetGuid(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt64(3)));
            }

            return list;
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }
    }

    public async Task<IReadOnlyList<BorrowingHistoryRow>> GetMemberBorrowingHistoryAsync(Guid memberId, CancellationToken ct = default)
    {
        var rows = await _db.Borrowings
            .AsNoTracking()
            .Where(b => b.MemberId == memberId)
            .OrderByDescending(b => b.CheckoutUtc)
            .Select(b => new BorrowingHistoryRow(
                b.Id,
                b.Book.Title,
                b.BookCopy.CopyCode,
                b.CheckoutUtc,
                b.DueUtc,
                b.ReturnedUtc,
                b.Status == BorrowingStatus.Active ? "Active" : "Returned"))
            .ToListAsync(ct);

        return rows;
    }

    public async Task<MemberBorrowingSummaryRow?> GetMemberBorrowingSummaryFromDbFunctionAsync(Guid memberId, CancellationToken ct = default)
    {
        await _db.Database.OpenConnectionAsync(ct);
        try
        {
            await using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText =
                "SELECT active_borrowings, returned_borrowings, total_unpaid_fine FROM get_member_borrowing_summary(@p_member_id)";

            var p = command.CreateParameter();
            p.ParameterName = "p_member_id";
            p.Value = memberId;
            command.Parameters.Add(p);

            await using var reader = await command.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct))
            {
                return null;
            }

            return new MemberBorrowingSummaryRow(
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetDecimal(2));
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }
    }
}
