using User.Domain.Enums;

namespace User.Application.Features.Users.GetUsers
{
    public record GetUsersQuery(UserRole? Role);
}