namespace Product.API.DTOs.Requests
{
    public record LoginRequest(
        string Email,
        string Password);
}