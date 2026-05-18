using ConsoleApp.Data;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;
using Microsoft.EntityFrameworkCore;
namespace ConsoleApp.Repositories;

public sealed class BorrowingRepository : IBorrowingRepository
{
    private readonly LibraryDbContext _db;

    public BorrowingRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken ct = default)
    {
        var strategy = _db.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var result = await action(ct);
                await tx.CommitAsync(ct);
                return result;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        });
    }

    public Task<Member?> GetMemberNoTrackAsync(Guid memberId, CancellationToken ct = default) =>
        _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, ct);

    public Task<decimal> SumUnpaidFinesForMemberAsync(Guid memberId, CancellationToken ct = default) =>
        _db.Fines.Where(f => f.MemberId == memberId).SumAsync(f => f.Amount - f.AmountPaid, ct);

    public Task<int> CountActiveBorrowingsAsync(Guid memberId, CancellationToken ct = default) =>
        _db.Borrowings.CountAsync(b => b.MemberId == memberId && b.Status == BorrowingStatus.Active, ct);

    public Task<BookCopy?> GetCopyWithBookNoTrackAsync(Guid copyId, CancellationToken ct = default) =>
        _db.BookCopies.Include(c => c.Book).AsNoTracking().FirstOrDefaultAsync(c => c.Id == copyId, ct);

    public Task<bool> HasActiveBorrowingOnSameBookAsync(Guid memberId, Guid bookId, CancellationToken ct = default) =>
        _db.Borrowings.AnyAsync(
            b => b.MemberId == memberId && b.BookId == bookId && b.Status == BorrowingStatus.Active,
            ct);

    public void AddBorrowing(Borrowing borrowing) =>
        _db.Borrowings.Add(borrowing);

    public async Task SetCopyStatusAsync(Guid copyId, BookCopyStatus status, CancellationToken ct = default)
    {
        var copy = await _db.BookCopies.FirstAsync(c => c.Id == copyId, ct);
        copy.Status = status;
    }

    public Task<Borrowing?> GetBorrowingNoTrackAsync(Guid borrowingId, CancellationToken ct = default) =>
        _db.Borrowings
            .AsNoTracking()
            .Include(b => b.Book)
            .Include(b => b.BookCopy)
            .Include(b => b.Member)
            .FirstOrDefaultAsync(b => b.Id == borrowingId, ct);

    public Task<Borrowing?> GetActiveBorrowingByCopyCodeNoTrackAsync(string copyCode, CancellationToken ct = default)
    {
        var normalized = copyCode.Trim().ToLowerInvariant();
        return _db.Borrowings
            .AsNoTracking()
            .Include(b => b.Book)
            .Include(b => b.BookCopy)
            .Include(b => b.Member)
            .Where(b => b.Status == BorrowingStatus.Active && b.BookCopy.CopyCode.ToLower() == normalized)
            .FirstOrDefaultAsync(ct);
    }

    public Task<Borrowing?> GetBorrowingTrackedForReturnAsync(Guid borrowingId, CancellationToken ct = default) =>
        _db.Borrowings.Include(b => b.BookCopy).FirstOrDefaultAsync(b => b.Id == borrowingId, ct);

    public void AddFine(Fine fine) =>
        _db.Fines.Add(fine);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}
