using EProject.Application.Abstractions.Content;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace EProject.Infrastructure.Repositories;
public sealed class ContactUsRepository : IContactUsRepository
{
    private readonly AppDbContext _db;
    public ContactUsRepository(AppDbContext db) => _db = db;

    public Task<ContactUs?> GetAsync(CancellationToken ct = default)
        => _db.ContactUs.FirstOrDefaultAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}