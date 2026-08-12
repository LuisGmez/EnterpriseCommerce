using Product.Application.DTOs;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Products.GetProducts
{
    public class GetProductsHandler
    {
        private readonly IProductRepository _productRepository;

        public GetProductsHandler(IProductRepository productRepository) { 
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> Handler(GetProductsQuery query)
        {
            var products =  await _productRepository.GetAll();

            return products.Select(product =>
            new ProductDto(
                product.Id,
                product.Name,
                product.Price,
                product.Stock));
        }
    }
}
