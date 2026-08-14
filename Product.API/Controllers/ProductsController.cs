using Microsoft.AspNetCore.Mvc;
using Product.API.DTOs.Requests;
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


        [HttpPost]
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
                new { id });
        }

        [HttpGet]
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

            var product = await _getProductsHandler.Handler(query);

            return Ok(product);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetProductByIdQuery(id);

            var product = await _getProductByIdHandler.Handler(query);

            if (product is null) {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteProductCommand(id);

            var deleted = await _deleteProductHandler.Handler(command);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateProductRequest request)
        {
            var updateCommand = new UpdateProductCommand(
                id,
                request.Name,
                request.Price,
                request.Stock);

            var updated = await _updateProductHandler.Handler(updateCommand);

            if(!updated)
            {
                return NotFound();
            }

            return NoContent();
        }


    }
}