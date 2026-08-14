namespace Product.Domain.Interfaces
{
    using Product.Domain.Entities;
    using Product.Domain.Models;

    public interface IProductRepository
    {
        Task Add(ProductEntity product);
        Task<ProductEntity?> GetById(Guid id);
        Task<PagedData<ProductEntity>> GetAll(
            ProductQueryCriteria criteria);
        Task Delete(ProductEntity product);
        Task Update(ProductEntity product);
    }
}
