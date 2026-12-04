public static class CustomMiddlewareExtensions
{
    public static IApplicationBuilder UseCustomSessionMiddleware(this IApplicationBuilder application)
    {
        application.UseMiddleware<CustomSessionMiddleware>();
        return application;
    }
}