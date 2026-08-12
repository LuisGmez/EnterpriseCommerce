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

        public async Task<bool> Handler(UpdateProductCommand command)
        {
            var product = await _productRepository.GetById(command.Id);

            if (product is null) {
                return false;
            }

            product.Update(
                command.Name,
                command.Price,
                command.Stock);

            await _productRepository.Update(product);

            return true;
        }
    }
}
