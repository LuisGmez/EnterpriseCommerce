using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product.API.DTOs.Requests;
using Product.API.DTOs.Responses;
using Product.Application.Common.Models;
using Product.Application.DTOs;
using Product.Application.Features.Products.CreateProduct;
using Product.Application.Features.Products.DeleteProduct;
using Product.Application.Features.Products.GetProductById;
using Product.Application.Features.Products.GetProducts;
using Product.Application.Features.Products.UpdateProduct;

namespace Product.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly CreateProductHandler _createProductHandler;
        private readonly GetProductsHandler _getProductsHandler;
        private readonly GetProductByIdHandler _getProductByIdHandler;
        private readonly DeleteProductHandler _deleteProductHandler;
        private readonly UpdateProductHandler _updateProductHandler;

        public ProductsController(
            CreateProductHandler createProductHandler,
            GetProductsHandler getProductsHandler,
            GetProductByIdHandler getProductByIdHandler,
            DeleteProductHandler deleteProductHandler,
            UpdateProductHandler updateProductHandler
            )
        {
            _createProductHandler = createProductHandler;
            _getProductsHandler = getProductsHandler;
            _getProductByIdHandler = getProductByIdHandler;
            _deleteProductHandler = deleteProductHandler;
            _updateProductHandler = updateProductHandler;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(CreateProductResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var command = new CreateProductCommand(
                request.Name,
                request.Price,
                request.Stock);

            var id = await _createProductHandler.Handle(command);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                new CreateProductResponse(id));
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetProductsRequest request)
        {
            var query = new GetProductsQuery(
                request.Page,
                request.PageSize,
                request.Search,
                request.MinPrice,
                request.MaxPrice,
                request.SortBy,
                request.SortDirection);

            var result = await _getProductsHandler.Handle(query);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetProductByIdQuery(id);

            var product = await _getProductByIdHandler.Handle(query);

            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteProductCommand(id);

            await _deleteProductHandler.Handle(command);

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateProductRequest request)
        {
            var updateCommand = new UpdateProductCommand(
                id,
                request.Name,
                request.Price,
                request.Stock);

            await _updateProductHandler.Handle(updateCommand);

            return NoContent();
        }
    }
}