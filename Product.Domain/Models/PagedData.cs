namespace Product.Domain.Models
{
    public class PagedData<T>
    {
        public IEnumerable<T> Items { get; init;} = [];
        public int TotalCount { get; init; }
    }
}
