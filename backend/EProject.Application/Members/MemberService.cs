namespace EProject.Application.Members;

public sealed class MemberService
{
    private readonly IMemberRepository _repo;

    public MemberService(IMemberRepository repo)
    {
        _repo = repo;
    }

    public async Task<IReadOnlyList<MemberDto>> GetMembersAsync(CancellationToken ct = default)
    {
        var users = await _repo.GetMembersAsync(ct);
        return users.Select(u => new MemberDto
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt,
            FullName = u.Profile?.FullName,
            PhoneNumber = u.Profile?.PhoneNumber,
            Occupation = u.Profile?.Occupation
        }).ToList();
    }

    public async Task<(bool Success, string? Error)> UpdateMemberStatusAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var user = await _repo.GetMemberByIdAsync(id, ct);
        if (user is null)
            return (false, "Member not found.");

        user.IsActive = isActive;

        if (isActive)
        {
            user.FailedLoginCount = 0;
            user.LockoutEndUtc = null;
            await _repo.RevokeRefreshTokensAndSaveAsync(user, revokeTokens: false, ct);
        }
        else
        {
            user.TokenVersion += 1;
            await _repo.RevokeRefreshTokensAndSaveAsync(user, revokeTokens: true, ct);
        }

        return (true, null);
    }
}
