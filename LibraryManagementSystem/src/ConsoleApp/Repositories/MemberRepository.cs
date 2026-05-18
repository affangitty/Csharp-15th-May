using ConsoleApp.Data;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp.Repositories;

public sealed class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _db;

    public MemberRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public Task<bool> EmailExistsCaseInsensitiveAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Members.AnyAsync(m => m.Email.ToLower() == normalized, ct);
    }

    public async Task AddAsync(Member member, CancellationToken ct = default)
    {
        _db.Members.Add(member);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Member>> GetAllOrderedByNameNoTrackAsync(CancellationToken ct = default) =>
        await _db.Members.OrderBy(m => m.FullName).AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<Member>> SearchByPhoneOrEmailNoTrackAsync(string term, CancellationToken ct = default) =>
        await _db.Members
            .AsNoTracking()
            .Where(m => m.Phone.Contains(term) || m.Email.ToLower().Contains(term.ToLower()))
            .OrderBy(m => m.FullName)
            .ToListAsync(ct);

    public Task<Member?> GetByIdNoTrackAsync(Guid memberId, CancellationToken ct = default) =>
        _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, ct);

    public Task<Member?> GetByPhoneExactNoTrackAsync(string phone, CancellationToken ct = default) =>
        _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Phone == phone.Trim(), ct);

    public Task<Member?> GetByEmailExactNoTrackAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Email.ToLower() == normalized, ct);
    }

    public Task<Member?> GetTrackedAsync(Guid memberId, CancellationToken ct = default) =>
        _db.Members.FirstOrDefaultAsync(m => m.Id == memberId, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}
