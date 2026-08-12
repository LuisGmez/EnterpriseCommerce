namespace Product.Application.Features.Products.CreateProduct
{
    public record CreateProductCommand(
        string Name,
        decimal Price,
        int Stock
     );
}
