using Microsoft.Extensions.DependencyInjection;
using User.Application.Features.Users.DeleteUser;
using User.Application.Features.Users.GetUserById;
using User.Application.Features.Users.GetUsers;
using User.Application.Features.Users.LoginUser;
using User.Application.Features.Users.PromoteUser;
using User.Application.Features.Users.RegisterUser;
using FluentValidation;

namespace User.Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddUserApplication(
            this IServiceCollection services)
        {
            services.AddScoped<RegisterUserHandler>();
            services.AddScoped<LoginUserHandler>();
            services.AddScoped<PromoteUserHandler>();
            services.AddScoped<GetUserByIdHandler>();
            services.AddScoped<GetUsersHandler>();
            services.AddScoped<DeleteUserHandler>();

            services.AddValidatorsFromAssemblyContaining<
                RegisterUserCommandValidator>();

            return services;
        }
    }
}