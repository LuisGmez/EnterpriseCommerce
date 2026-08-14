using Product.Application.common.Models;
using Product.Application.DTOs;
using Product.Domain.Interfaces;
using Product.Domain.Models;

namespace Product.Application.Features.Products.GetProducts
{
    public class GetProductsHandler
    {
        private readonly IProductRepository _productRepository;

        public GetProductsHandler(IProductRepository productRepository) { 
            _productRepository = productRepository;
        }

        public async Task<PagedResult<ProductDto>> Handler(GetProductsQuery query)
        {
            if(query.Page < 1)
            {
                throw new ArgumentException(
                    "Page must be greater than or equal to 1.");
            }

            if (query.PageSize < 1 || query.PageSize > 100)
            {
                throw new ArgumentException(
                    "PageSize must be between 1 and 100.");
            }

            var criteria = new ProductQueryCriteria
            {
                Page = query.Page,
                PageSize = query.PageSize,
                Search = query.Search,
                MinPrice = query.MinPrice,
                MaxPrice = query.MaxPrice,
                SortBy = query.SortBy,
                SortDirection = query.SortDirection
            };

            var result = await _productRepository.GetAll(criteria);

            var products = result.Items.Select(product =>
            new ProductDto(
                product.Id,
                product.Name,
                product.Price,
                product.Stock));

            return new PagedResult<ProductDto>
            {
                Items = products,
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)query.PageSize)
            };
        }
    }
}
