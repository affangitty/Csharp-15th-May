namespace ConsoleApp.Interfaces;

public interface IReportService
{
    Task<IReadOnlyList<ActiveBorrowingRow>> GetCurrentlyBorrowedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OverdueRow>> GetOverdueBooksAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MemberFineRow>> GetMembersWithPendingFinesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MostBorrowedRow>> GetMostBorrowedBooksAsync(int top = 10, CancellationToken ct = default);
    Task<IReadOnlyList<AvailableBookByCategoryRow>> GetAvailableBooksByCategoryFromDbFunctionAsync(string categoryName, CancellationToken ct = default);
    Task<IReadOnlyList<BorrowingHistoryRow>> GetMemberBorrowingHistoryAsync(Guid memberId, CancellationToken ct = default);
    Task<MemberBorrowingSummaryRow?> GetMemberBorrowingSummaryFromDbFunctionAsync(Guid memberId, CancellationToken ct = default);
}

public sealed record ActiveBorrowingRow(
    Guid BorrowingId,
    string MemberName,
    string BookTitle,
    string CopyCode,
    DateTime DueUtc);

public sealed record OverdueRow(
    Guid BorrowingId,
    string MemberName,
    string BookTitle,
    DateTime DueUtc,
    int DaysOverdue);

public sealed record MemberFineRow(Guid MemberId, string MemberName, decimal UnpaidTotal);

public sealed record MostBorrowedRow(Guid BookId, string Title, string Author, int TimesBorrowed);

public sealed record AvailableBookByCategoryRow(Guid BookId, string Title, string Author, long AvailableCopyCount);

public sealed record BorrowingHistoryRow(
    Guid BorrowingId,
    string BookTitle,
    string CopyCode,
    DateTime CheckoutUtc,
    DateTime DueUtc,
    DateTime? ReturnedUtc,
    string Status);

public sealed record MemberBorrowingSummaryRow(long ActiveBorrowings, long ReturnedBorrowings, decimal TotalUnpaidFine);
