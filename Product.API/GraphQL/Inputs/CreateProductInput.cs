namespace Product.API.GraphQL.Inputs
{
    public record CreateProductInput(
        string Name,
        decimal Price,
        int Stock);
}