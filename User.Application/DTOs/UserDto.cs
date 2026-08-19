namespace User.Application.DTOs
{
    public record UserDto(
        Guid Id,
        string Email,
        string Role);
}