namespace ConsoleApp.Interfaces;

public interface IReportRepository
{
    Task<IReadOnlyList<ActiveBorrowingRow>> GetCurrentlyBorrowedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OverdueRow>> GetOverdueBooksAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MemberFineRow>> GetMembersWithPendingFinesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MostBorrowedRow>> GetMostBorrowedBooksAsync(int top, CancellationToken ct = default);
    Task<IReadOnlyList<AvailableBookByCategoryRow>> GetAvailableBooksByCategoryFromDbFunctionAsync(Guid categoryId, CancellationToken ct = default);
    Task<IReadOnlyList<BorrowingHistoryRow>> GetMemberBorrowingHistoryAsync(Guid memberId, CancellationToken ct = default);
    Task<MemberBorrowingSummaryRow?> GetMemberBorrowingSummaryFromDbFunctionAsync(Guid memberId, CancellationToken ct = default);
}
