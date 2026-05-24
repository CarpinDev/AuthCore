namespace AuthCore.Presentation.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers();
        return services;
    }

    public static WebApplication UsePresentation(this WebApplication app)
    {
        app.MapControllers();
        return app;
    }
}