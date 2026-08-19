using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Product.API.Configuration;
using Product.API.GraphQL.Errors;
using Product.API.GraphQL.Mutations;
using Product.API.GraphQL.Queries;
using Product.API.Middlaware;
using Product.API.DTOs.Responses;
using Product.Application.DependencyInjection;
using Product.Infrastructure.DependencyInjection;


namespace Product.API
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection("Jwt"));

            var jwtSettings = builder.Configuration
            .GetSection("Jwt")
            .Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.Key))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();

                            context.Response.StatusCode =
                                StatusCodes.Status401Unauthorized;

                            await context.Response.WriteAsJsonAsync(
                                new ErrorResponse(
                                    StatusCodes.Status401Unauthorized,
                                    "Authentication is required."));
                        },

                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode =
                                StatusCodes.Status403Forbidden;

                            await context.Response.WriteAsJsonAsync(
                                new ErrorResponse(
                                    StatusCodes.Status403Forbidden,
                                    "You do not have permission to perform this action."));
                        }
                    };
                });

            builder.Services.AddAuthorization();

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

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token."
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });


            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapGraphQL();

            app.Run();
        }
    }
}
