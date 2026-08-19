using Product.Application.Exceptions;
using Product.Domain.Interfaces;

namespace Product.Application.Features.Products.UpdateProduct
{
    public class UpdateProductHandler
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task Handle(UpdateProductCommand command)
        {
            var product = await _productRepository.GetById(command.Id);

            if (product is null)
            {
                throw new NotFoundException("Product not found.");
            }

            product.Update(
                command.Name,
                command.Price,
                command.Stock);

            await _productRepository.Update(product);
        }
    }
}
