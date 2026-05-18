using ConsoleApp.Data;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp.Repositories;

public sealed class FineRepository : IFineRepository
{
    private readonly LibraryDbContext _db;

    public FineRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public Task<decimal> SumUnpaidByMemberAsync(Guid memberId, CancellationToken ct = default) =>
        _db.Fines.Where(f => f.MemberId == memberId).SumAsync(f => f.Amount - f.AmountPaid, ct);

    public async Task<decimal> CalculateMemberFineFromDatabaseAsync(Guid memberId, CancellationToken ct = default)
    {
        await _db.Database.OpenConnectionAsync(ct);
        try
        {
            await using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT calculate_member_fine(@p_member_id)";
            var p = command.CreateParameter();
            p.ParameterName = "p_member_id";
            p.Value = memberId;
            command.Parameters.Add(p);

            var scalar = await command.ExecuteScalarAsync(ct);
            return scalar is null or DBNull ? 0m : Convert.ToDecimal(scalar);
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }
    }

    public async Task<IReadOnlyList<Fine>> GetPendingFinesNoTrackAsync(Guid memberId, CancellationToken ct = default) =>
        await _db.Fines
            .AsNoTracking()
            .Where(f => f.MemberId == memberId && f.Amount > f.AmountPaid)
            .OrderBy(f => f.CreatedAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Fine>> GetPendingFinesTrackedOrderedAsync(Guid memberId, CancellationToken ct = default) =>
        await _db.Fines
            .Where(f => f.MemberId == memberId && f.Amount > f.AmountPaid)
            .OrderBy(f => f.CreatedAtUtc)
            .ToListAsync(ct);

    public Task AddPaymentAsync(FinePayment payment, CancellationToken ct = default)
    {
        _db.FinePayments.Add(payment);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<FinePayment>> GetPaymentHistoryNoTrackAsync(Guid memberId, CancellationToken ct = default) =>
        await _db.FinePayments
            .AsNoTracking()
            .Where(p => p.MemberId == memberId)
            .OrderByDescending(p => p.PaidAtUtc)
            .ToListAsync(ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}
