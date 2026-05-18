using ConsoleApp.Models;

namespace ConsoleApp.Interfaces;

public interface IBorrowingService
{
    Task<Borrowing> BorrowAsync(Guid memberId, Guid bookCopyId, CancellationToken ct = default);
    Task<Borrowing> ResolveBorrowingForReturnAsync(string borrowingIdOrCopyCode, CancellationToken ct = default);
    Task<Borrowing> ReturnAsync(Guid borrowingId, DateTime? returnedAtUtc = null, CancellationToken ct = default);
}
