using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Product.Domain.Interfaces;
using Product.Infrastructure.Persistence;
using Product.Infrastructure.Persistence.Repositories;

namespace Product.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddProductInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration) {

            services.AddDbContext<ProductDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("ProductDatabase")));

            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
