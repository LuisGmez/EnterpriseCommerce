namespace EnterpriseCommerce.Gateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services
                .AddReverseProxy()
                .LoadFromConfig(
                    builder.Configuration.GetSection("ReverseProxy"));

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint(
                        "/swagger/product/swagger/v1/swagger.json",
                        "Product API");

                    options.SwaggerEndpoint(
                        "/swagger/user/swagger/v1/swagger.json",
                        "User API");
                });
            }

            app.MapReverseProxy();

            app.Run();
        }
    }
}