using ConsoleApp.Exceptions;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;

namespace ConsoleApp.Services;

public sealed class FineService : IFineService
{
    private readonly IFineRepository _fines;

    public FineService(IFineRepository fines)
    {
        _fines = fines;
    }

    public Task<decimal> GetUnpaidFineTotalAsync(Guid memberId, CancellationToken ct = default) =>
        _fines.SumUnpaidByMemberAsync(memberId, ct);

    public Task<decimal> GetUnpaidFineTotalFromDatabaseFunctionAsync(Guid memberId, CancellationToken ct = default) =>
        _fines.CalculateMemberFineFromDatabaseAsync(memberId, ct);

    public Task<IReadOnlyList<Fine>> GetPendingFinesAsync(Guid memberId, CancellationToken ct = default) =>
        _fines.GetPendingFinesNoTrackAsync(memberId, ct);

    public async Task PayFineAsync(Guid memberId, decimal paymentAmount, CancellationToken ct = default)
    {
        if (paymentAmount <= 0)
        {
            throw new LibraryValidationException("Payment amount must be positive.");
        }

        var unpaidTotal = await _fines.SumUnpaidByMemberAsync(memberId, ct);
        if (unpaidTotal <= 0)
        {
            throw new LibraryValidationException("This member has no pending fines.");
        }

        if (paymentAmount > unpaidTotal)
        {
            throw new LibraryValidationException(
                $"Payment ₹{paymentAmount:N2} exceeds pending balance ₹{unpaidTotal:N2}.");
        }

        var fines = await _fines.GetPendingFinesTrackedOrderedAsync(memberId, ct);
        var remaining = paymentAmount;
        var now = DateTime.UtcNow;

        foreach (var fine in fines)
        {
            if (remaining <= 0)
            {
                break;
            }

            var owed = fine.Amount - fine.AmountPaid;
            var slice = owed < remaining ? owed : remaining;
            fine.AmountPaid += slice;
            remaining -= slice;

            await _fines.AddPaymentAsync(
                new FinePayment
                {
                    Id = Guid.NewGuid(),
                    FineId = fine.Id,
                    MemberId = memberId,
                    Amount = slice,
                    PaidAtUtc = now
                },
                ct);
        }

        await _fines.SaveChangesAsync(ct);
    }

    public Task<IReadOnlyList<FinePayment>> GetFinePaymentHistoryAsync(Guid memberId, CancellationToken ct = default) =>
        _fines.GetPaymentHistoryNoTrackAsync(memberId, ct);
}
