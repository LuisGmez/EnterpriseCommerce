namespace User.Application.Features.Users.RegisterUser
{
    public record RegisterUserCommand(
        string Email,
        string Password);
}