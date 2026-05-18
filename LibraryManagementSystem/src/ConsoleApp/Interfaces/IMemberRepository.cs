using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Interfaces;

public interface IMemberRepository
{
    Task<bool> EmailExistsCaseInsensitiveAsync(string email, CancellationToken ct = default);
    Task AddAsync(Member member, CancellationToken ct = default);
    Task<IReadOnlyList<Member>> GetAllOrderedByNameNoTrackAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Member>> SearchByPhoneOrEmailNoTrackAsync(string term, CancellationToken ct = default);
    Task<Member?> GetByIdNoTrackAsync(Guid memberId, CancellationToken ct = default);
    Task<Member?> GetByPhoneExactNoTrackAsync(string phone, CancellationToken ct = default);
    Task<Member?> GetByEmailExactNoTrackAsync(string email, CancellationToken ct = default);
    Task<Member?> GetTrackedAsync(Guid memberId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
