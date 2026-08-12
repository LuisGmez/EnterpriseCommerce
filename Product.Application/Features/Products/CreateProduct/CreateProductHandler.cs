using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Products.CreateProduct
{
    public class CreateProductHandler
    {
        private readonly IProductRepository _productRepository;

        public CreateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Guid> Handle(CreateProductCommand command)
        {
            var product = new ProductEntity(
                command.Name,
                command.Price,
                command.Stock);

            await _productRepository.Add(product);

            return product.Id;
        }
    }
}
