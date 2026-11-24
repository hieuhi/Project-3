using EProject.Application.Abstractions.Interactions;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;

namespace EProject.Infrastructure.Repositories;

public sealed class EmailInvitationRepository : IEmailInvitationRepository
{
    private readonly AppDbContext _db;
    public EmailInvitationRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(EmailInvitation invitation, CancellationToken ct = default) 
        => await _db.EmailInvitations.AddAsync(invitation, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) 
        => _db.SaveChangesAsync(ct);
}