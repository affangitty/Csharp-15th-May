using ConsoleApp.Models;

namespace ConsoleApp.Interfaces;

public interface IFineRepository
{
    Task<decimal> SumUnpaidByMemberAsync(Guid memberId, CancellationToken ct = default);
    Task<decimal> CalculateMemberFineFromDatabaseAsync(Guid memberId, CancellationToken ct = default);
    Task<IReadOnlyList<Fine>> GetPendingFinesNoTrackAsync(Guid memberId, CancellationToken ct = default);
    Task<IReadOnlyList<Fine>> GetPendingFinesTrackedOrderedAsync(Guid memberId, CancellationToken ct = default);
    Task AddPaymentAsync(FinePayment payment, CancellationToken ct = default);
    Task<IReadOnlyList<FinePayment>> GetPaymentHistoryNoTrackAsync(Guid memberId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
