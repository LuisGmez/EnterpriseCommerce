namespace Product.Application.Features.Products.GetProducts
{
    public record GetProductsQuery(
        int Page,
        int PageSize,
        string? Search,
        decimal? MinPrice,
        decimal? MaxPrice,
        string? SortBy,
        string? SortDirection);
}
