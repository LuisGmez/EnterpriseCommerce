namespace Product.API.DTOs.Requests
{
    public record UpdateProductRequest(
        string Name,
        decimal Price,
        int Stock);
}