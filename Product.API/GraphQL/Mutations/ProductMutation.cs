using Product.API.GraphQL.Inputs;
using Product.API.GraphQL.Payloads;
using Product.Application.Features.Products.CreateProduct;
using Product.Application.Features.Products.DeleteProduct;
using Product.Application.Features.Products.UpdateProduct;

namespace Product.API.GraphQL.Mutations
{
    public class ProductMutation
    {
        public async Task<CreateProductPayload> CreateProduct(
            CreateProductHandler handler,
            CreateProductInput input)
        {
            var command = new CreateProductCommand(
            input.Name,
            input.Price,
            input.Stock);

            var id = await handler.Handle(command);

            return new CreateProductPayload(
                id,
                "Product created successfully.");
        }

        public async Task<UpdateProductPayload> UpdateProduct(
            UpdateProductHandler handler,
            UpdateProductInput input)
        {
            var command = new UpdateProductCommand(
                input.Id,
                input.Name,
                input.Price,
                input.Stock);

            var success = await handler.Handler(command);

            return new UpdateProductPayload(
                success,
                success
                    ? "Product updated successfully."
                    : "Product not found.");
        }

        public async Task<DeleteProductPayload> DeleteProduct(
            DeleteProductHandler handler,
            Guid id)
        {
            var command = new DeleteProductCommand(id);

            var success = await handler.Handler(command);

            return new DeleteProductPayload(
                success,
                success
                    ? "Product deleted successfully."
                    : "Product not found.");
        }
    }
}
