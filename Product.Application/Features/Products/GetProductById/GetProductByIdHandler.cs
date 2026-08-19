using Product.Application.DTOs;
using Product.Application.Exceptions;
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

        public async Task<ProductDto> Handle(GetProductByIdQuery query)
        {
            var product = await _productRepository.GetById(query.Id);

            if (product is null)
            {
                throw new NotFoundException("Product not found.");
            }

            return new ProductDto(
                product.Id,
                product.Name,
                product.Price,
                product.Stock);
        }
    }
}
