namespace User.API.DTOs.Requests
{
    public record RegisterUserRequest(
        string Email,
        string Password);
}