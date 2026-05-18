using ConsoleApp.Models;

namespace ConsoleApp.Interfaces;

public interface IFineService
{
    Task<decimal> GetUnpaidFineTotalAsync(Guid memberId, CancellationToken ct = default);
    Task<decimal> GetUnpaidFineTotalFromDatabaseFunctionAsync(Guid memberId, CancellationToken ct = default);
    Task<IReadOnlyList<Fine>> GetPendingFinesAsync(Guid memberId, CancellationToken ct = default);
    Task PayFineAsync(Guid memberId, decimal paymentAmount, CancellationToken ct = default);
    Task<IReadOnlyList<FinePayment>> GetFinePaymentHistoryAsync(Guid memberId, CancellationToken ct = default);
}
