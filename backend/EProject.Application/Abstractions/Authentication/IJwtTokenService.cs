using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.Authentication;

public interface IJwtTokenService
{
    string CreateToken(User user);
}