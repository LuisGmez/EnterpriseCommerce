namespace User.Application.Features.Users.LoginUser
{
    public record LoginUserCommand(
        string Email,
        string Password);
}