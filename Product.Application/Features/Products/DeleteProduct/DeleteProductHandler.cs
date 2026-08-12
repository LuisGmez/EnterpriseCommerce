using Product.Domain.Interfaces;

namespace Product.Application.Features.Products.DeleteProduct
{
    public class DeleteProductHandler
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handler(DeleteProductCommand command)
        {
            var product = await _productRepository.GetById(command.Id);

            if (product is null)
            {
                return false;
            }

            await _productRepository.Delete(product);

            return true;
        }
    }
}