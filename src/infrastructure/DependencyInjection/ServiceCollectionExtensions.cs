using AuthCore.Application.Abstractions.Services;
using AuthCore.Infrastructure.Services;

namespace AuthCore.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}