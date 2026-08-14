namespace Product.Domain.Models
{
    public class ProductQueryCriteria
    {
        public int Page { get; init; }
        public int PageSize { get; init; }
        public string? Search { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public string? SortBy { get; init; }
        public string? SortDirection { get; init; }
    }
}