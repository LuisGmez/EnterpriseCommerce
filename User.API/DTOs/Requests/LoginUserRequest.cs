namespace User.API.DTOs.Requests
{
    public record LoginUserRequest(
        string Email,
        string Password);
}