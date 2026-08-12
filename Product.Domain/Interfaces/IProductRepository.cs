namespace Product.Domain.Interfaces
{
    using Product.Domain.Entities;
    public interface IProductRepository
    {
        Task Add(ProductEntity product);
        Task<ProductEntity?> GetById(Guid id);
        Task<IEnumerable<ProductEntity>> GetAll();
        Task Delete(ProductEntity product);
        Task Update(ProductEntity product);
    }
}
