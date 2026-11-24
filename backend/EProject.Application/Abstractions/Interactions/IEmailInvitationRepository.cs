using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.Interactions;
public interface IEmailInvitationRepository
{
    Task AddAsync(EmailInvitation invitation, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}