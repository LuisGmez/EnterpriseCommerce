using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Product.Application.Features.Products.CreateProduct;
using Product.Application.Features.Products.DeleteProduct;
using Product.Application.Features.Products.GetProductById;
using Product.Application.Features.Products.GetProducts;
using Product.Application.Features.Products.UpdateProduct;

namespace Product.Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddProductApplication(
            this IServiceCollection services)
        {
            services.AddScoped<CreateProductHandler>();
            services.AddScoped<GetProductsHandler>();
            services.AddScoped<GetProductByIdHandler>();
            services.AddScoped<DeleteProductHandler>();
            services.AddScoped<UpdateProductHandler>();

            services.AddValidatorsFromAssemblyContaining<
                GetProductsQueryValidator>();

            return services;
        }
    }
}