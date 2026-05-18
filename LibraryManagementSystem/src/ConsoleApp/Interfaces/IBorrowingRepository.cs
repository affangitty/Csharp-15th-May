using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Interfaces;

public interface IBorrowingRepository
{
    Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken ct = default);
    Task<Member?> GetMemberNoTrackAsync(Guid memberId, CancellationToken ct = default);
    Task<decimal> SumUnpaidFinesForMemberAsync(Guid memberId, CancellationToken ct = default);
    Task<int> CountActiveBorrowingsAsync(Guid memberId, CancellationToken ct = default);
    Task<BookCopy?> GetCopyWithBookNoTrackAsync(Guid copyId, CancellationToken ct = default);
    Task<bool> HasActiveBorrowingOnSameBookAsync(Guid memberId, Guid bookId, CancellationToken ct = default);
    void AddBorrowing(Borrowing borrowing);
    Task SetCopyStatusAsync(Guid copyId, BookCopyStatus status, CancellationToken ct = default);
    Task<Borrowing?> GetBorrowingNoTrackAsync(Guid borrowingId, CancellationToken ct = default);
    Task<Borrowing?> GetActiveBorrowingByCopyCodeNoTrackAsync(string copyCode, CancellationToken ct = default);
    Task<Borrowing?> GetBorrowingTrackedForReturnAsync(Guid borrowingId, CancellationToken ct = default);
    void AddFine(Fine fine);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
