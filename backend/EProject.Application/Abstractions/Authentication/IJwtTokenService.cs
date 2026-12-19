using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.Authentication;

public interface IJwtTokenService
{
    string CreateToken(User user);
    string GenerateSecureToken();
    string HashToken(string rawToken);
}