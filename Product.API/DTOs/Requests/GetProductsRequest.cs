namespace Product.API.DTOs.Requests
{
    public record GetProductsRequest
    (
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null,
        string? SortBy = null,
        string? SortDirection = null
    );
}
