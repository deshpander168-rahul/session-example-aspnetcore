public class CustomSessionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly CustomSessionStore _store;
    private readonly CustomMiddlewareOptions _customMiddlewareOptions;

    public CustomSessionMiddleware
        (RequestDelegate next, CustomSessionStore customSessionStore, CustomMiddlewareOptions customMiddlewareOptions) // DI handles this.
    {
        _next = next;
        _store = customSessionStore;
        _customMiddlewareOptions = customMiddlewareOptions;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"Our custom session handler middleware is running!");
        string sessionCookieName = _customMiddlewareOptions.SessionCookieName;
        // check cookie for session management si there.
        string? sessionId = context.Request.Cookies[sessionCookieName] ?? string.Empty;
        // if request has no session Id, OR, the session id passed to us, by the request, is not in our memory anymore.
        if (string.IsNullOrEmpty(sessionId) || !_store.Sessions.ContainsKey(sessionId))
        {
            sessionId = Guid.NewGuid().ToString(); // new session Id
            _store.Sessions[sessionId] = new Dictionary<string, byte[]>();
            context.Response.Cookies.Append(sessionCookieName, sessionId);
        }
        context.Session = new CustomSession(sessionId, _store.Sessions[sessionId]);
        Console.WriteLine($"Total sessions we're tracking: {_store.Sessions.Count}");
        await _next(context);
    }
}