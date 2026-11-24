using EProject.Domain.Entities;
namespace EProject.Application.Members;
public interface IMemberRepository
{
    Task<IReadOnlyList<User>> GetMembersAsync(CancellationToken ct = default);
}