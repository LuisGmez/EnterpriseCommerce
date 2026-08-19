namespace Product.API.DTOs.Responses
{
    public record ErrorResponse(
        int Status,
        string Message);
}