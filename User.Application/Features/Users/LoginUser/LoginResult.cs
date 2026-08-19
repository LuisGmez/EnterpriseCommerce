namespace User.Application.Features.Users.LoginUser
{
    public record LoginResult(
        Guid UserId,
        string Email,
        string Role,
        string Token);
}