using EProject.Domain.Entities;

namespace EProject.Application.Members;

public interface IMemberRepository
{
    Task<IReadOnlyList<User>> GetMembersAsync(CancellationToken ct = default);
    Task<User?> GetMemberByIdAsync(int id, CancellationToken ct = default);
    Task RevokeRefreshTokensAndSaveAsync(User user, bool revokeTokens, CancellationToken ct = default);
}
