public static class CustomSessionExtensions
{
    public static IServiceCollection AddCustomSession
        (this IServiceCollection services, Action<CustomMiddlewareOptions>? configure = null)
    {
        var options = new CustomMiddlewareOptions();
        configure?.Invoke(options);
        services.AddSingleton<CustomSessionStore>();
        services.AddSingleton(options);
        return services;
    }
}