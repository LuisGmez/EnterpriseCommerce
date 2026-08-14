namespace Product.API.GraphQL.Inputs
{
    public record UpdateProductInput(
        Guid Id,
        string Name,
        decimal Price,
        int Stock);
}