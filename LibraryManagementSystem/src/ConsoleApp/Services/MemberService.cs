using ConsoleApp.Exceptions;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Services;

public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _members;

    public MemberService(IMemberRepository members)
    {
        _members = members;
    }

    public async Task<Member> AddMemberAsync(string fullName, string phone, string email, MembershipType membershipType, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new LibraryValidationException("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new LibraryValidationException("Phone is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new LibraryValidationException("Email is required.");
        }

        if (await _members.EmailExistsCaseInsensitiveAsync(email, ct))
        {
            throw new LibraryValidationException("A member with this email already exists.");
        }

        var member = new Member
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Email = email.Trim(),
            MembershipType = membershipType,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _members.AddAsync(member, ct);
        return member;
    }

    public Task<IReadOnlyList<Member>> GetAllMembersAsync(CancellationToken ct = default) =>
        _members.GetAllOrderedByNameNoTrackAsync(ct);

    public async Task<IReadOnlyList<Member>> SearchMembersAsync(string phoneOrEmailFragment, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(phoneOrEmailFragment))
        {
            return Array.Empty<Member>();
        }

        var term = phoneOrEmailFragment.Trim();
        return await _members.SearchByPhoneOrEmailNoTrackAsync(term, ct);
    }

    public async Task<Member> ResolveMemberAsync(string phoneEmailOrId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(phoneEmailOrId))
        {
            throw new LibraryValidationException("Enter the member's phone, email, or id.");
        }

        var input = phoneEmailOrId.Trim();

        if (Guid.TryParse(input, out var id))
        {
            return await _members.GetByIdNoTrackAsync(id, ct)
                   ?? throw new LibraryValidationException("Member not found.");
        }

        var byPhone = await _members.GetByPhoneExactNoTrackAsync(input, ct);
        if (byPhone is not null)
        {
            return byPhone;
        }

        var byEmail = await _members.GetByEmailExactNoTrackAsync(input, ct);
        if (byEmail is not null)
        {
            return byEmail;
        }

        var matches = await _members.SearchByPhoneOrEmailNoTrackAsync(input, ct);
        return matches.Count switch
        {
            0 => throw new LibraryValidationException($"No member found for '{input}'."),
            1 => matches[0],
            _ => throw new LibraryValidationException(
                $"Multiple members match '{input}'. Use full phone or email, or the member id from View all members.")
        };
    }

    public async Task UpdateMembershipTypeAsync(Guid memberId, MembershipType newType, CancellationToken ct = default)
    {
        var member = await _members.GetTrackedAsync(memberId, ct)
                     ?? throw new LibraryValidationException("Member not found.");
        member.MembershipType = newType;
        await _members.SaveChangesAsync(ct);
    }

    public async Task DeactivateMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        var member = await _members.GetTrackedAsync(memberId, ct)
                     ?? throw new LibraryValidationException("Member not found.");
        member.IsActive = false;
        await _members.SaveChangesAsync(ct);
    }

    public async Task ActivateMemberAsync(Guid memberId, CancellationToken ct = default)
    {
        var member = await _members.GetTrackedAsync(memberId, ct)
                     ?? throw new LibraryValidationException("Member not found.");
        member.IsActive = true;
        await _members.SaveChangesAsync(ct);
    }
}
