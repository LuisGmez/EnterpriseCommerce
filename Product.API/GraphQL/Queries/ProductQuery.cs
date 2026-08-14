using Product.Application.Common.Models;
using Product.Application.DTOs;
using Product.Application.Features.Products.GetProducts;
using Product.Application.Features.Products.GetProductById;
using Product.API.GraphQL.Inputs;

namespace Product.API.GraphQL.Queries
{
    public class ProductQuery
    {
        public async Task<PagedResult<ProductDto>> GetProducts(
            GetProductsHandler handler,
            GetProductsInput input)
        {
            var query = new GetProductsQuery(
                input.Page,
                input.PageSize,
                input.Search,
                input.MinPrice,
                input.MaxPrice,
                input.SortBy,
                input.SortDirection);

            return await handler.Handler(query);
        }

        public async Task<ProductDto?> GetProductById(
            GetProductByIdHandler handler,
            Guid id)
            {
            var query = new GetProductByIdQuery(id);

            return await handler.Handler(query);
        }
    }
}
