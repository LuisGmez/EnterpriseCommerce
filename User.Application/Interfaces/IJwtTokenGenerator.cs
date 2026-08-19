using User.Domain.Enums;

namespace User.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(
            Guid userId,
            string email,
            UserRole role);
    }
}