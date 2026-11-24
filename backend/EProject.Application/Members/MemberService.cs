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
}