using Product.Application.DTOs;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Products.GetProductById
{
    public class GetProductByIdHandler
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto?> Handler(GetProductByIdQuery query)
        {
            var product = await _productRepository.GetById(query.Id);

            if (product is null)
            {
                return null;
            }

            return new ProductDto(
                product.Id,
                product.Name,
                product.Price,
                product.Stock);
        }
    }
}
