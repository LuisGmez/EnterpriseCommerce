using FluentValidation;
using Product.Application.Common.Models;
using Product.Application.DTOs;
using Product.Domain.Interfaces;
using Product.Domain.Models;

namespace Product.Application.Features.Products.GetProducts
{
    public class GetProductsHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IValidator<GetProductsQuery> _validator;

        public GetProductsHandler(
            IProductRepository productRepository,
            IValidator<GetProductsQuery> validator) { 
            _productRepository = productRepository;
            _validator = validator;
        }

        public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery query)
        {
            await _validator.ValidateAndThrowAsync(query);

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
