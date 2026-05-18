using ConsoleApp.Interfaces;

namespace ConsoleApp.Services;

public sealed class ReportService : IReportService
{
    private readonly IReportRepository _reports;
    private readonly IBookCatalogService _catalog;

    public ReportService(IReportRepository reports, IBookCatalogService catalog)
    {
        _reports = reports;
        _catalog = catalog;
    }

    public Task<IReadOnlyList<ActiveBorrowingRow>> GetCurrentlyBorrowedAsync(CancellationToken ct = default) =>
        _reports.GetCurrentlyBorrowedAsync(ct);

    public Task<IReadOnlyList<OverdueRow>> GetOverdueBooksAsync(CancellationToken ct = default) =>
        _reports.GetOverdueBooksAsync(ct);

    public Task<IReadOnlyList<MemberFineRow>> GetMembersWithPendingFinesAsync(CancellationToken ct = default) =>
        _reports.GetMembersWithPendingFinesAsync(ct);

    public Task<IReadOnlyList<MostBorrowedRow>> GetMostBorrowedBooksAsync(int top = 10, CancellationToken ct = default) =>
        _reports.GetMostBorrowedBooksAsync(top, ct);

    public async Task<IReadOnlyList<AvailableBookByCategoryRow>> GetAvailableBooksByCategoryFromDbFunctionAsync(
        string categoryName,
        CancellationToken ct = default)
    {
        var category = await _catalog.ResolveCategoryAsync(categoryName, ct);
        return await _reports.GetAvailableBooksByCategoryFromDbFunctionAsync(category.Id, ct);
    }

    public Task<IReadOnlyList<BorrowingHistoryRow>> GetMemberBorrowingHistoryAsync(Guid memberId, CancellationToken ct = default) =>
        _reports.GetMemberBorrowingHistoryAsync(memberId, ct);

    public Task<MemberBorrowingSummaryRow?> GetMemberBorrowingSummaryFromDbFunctionAsync(Guid memberId, CancellationToken ct = default) =>
        _reports.GetMemberBorrowingSummaryFromDbFunctionAsync(memberId, ct);
}
