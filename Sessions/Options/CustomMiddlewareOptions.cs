public class CustomMiddlewareOptions
{
    public const string SectionName = "CustomSession";

    public string SessionCookieName { get; set; } = "CustomCookie";

    public TimeSpan IdleTimeout { get; set; } = TimeSpan.FromSeconds(10); // for testing

}