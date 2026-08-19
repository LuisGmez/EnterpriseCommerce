namespace User.Application.Features.Users.DeleteUser
{
    public record DeleteUserCommand(
        Guid Id,
        Guid CurrentUserId);
}