namespace Product.API.DTOs.Requests
{
    public record CreateProductRequest(
    string Name,
    decimal Price,
    int Stock);
}
