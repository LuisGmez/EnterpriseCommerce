using Product.API.GraphQL.Errors;
using Product.API.GraphQL.Mutations;
using Product.API.GraphQL.Queries;
using Product.API.Middlaware;
using Product.Application.DependencyInjection;
using Product.Infrastructure.DependencyInjection;

namespace Product.API
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services
                 .AddGraphQLServer()
                 .AddQueryType<ProductQuery>()
                 .AddMutationType<ProductMutation>()
                 .AddErrorFilter<GraphQLErrorFilter>()
                 .ModifyRequestOptions(options =>
                 {
                    options.IncludeExceptionDetails = false;
                 });
            builder.Services.AddProductApplication();
            builder.Services.AddProductInfrastructure(
            builder.Configuration);


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.MapGraphQL();

            app.Run();
        }
    }
}
