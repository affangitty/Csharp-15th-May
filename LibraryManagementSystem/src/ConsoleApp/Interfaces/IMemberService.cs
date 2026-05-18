using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Interfaces;

public interface IMemberService
{
    Task<Member> AddMemberAsync(string fullName, string phone, string email, MembershipType membershipType, CancellationToken ct = default);
    Task<IReadOnlyList<Member>> GetAllMembersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Member>> SearchMembersAsync(string phoneOrEmailFragment, CancellationToken ct = default);
    Task<Member> ResolveMemberAsync(string phoneEmailOrId, CancellationToken ct = default);
    Task UpdateMembershipTypeAsync(Guid memberId, MembershipType newType, CancellationToken ct = default);
    Task DeactivateMemberAsync(Guid memberId, CancellationToken ct = default);
    Task ActivateMemberAsync(Guid memberId, CancellationToken ct = default);
}
