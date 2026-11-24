using EProject.Domain.Entities;
namespace EProject.Application.Abstractions.Content;
public interface IContactUsRepository
{
    Task<ContactUs?> GetAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}