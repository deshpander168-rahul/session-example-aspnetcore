var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCustomSession((options) =>
{
    builder.Configuration
        .GetSection(CustomMiddlewareOptions.SectionName)
        .Bind(options);
});

var app = builder.Build();

app.UseCustomSessionMiddleware();

// Simulate storing something in the session.
app.MapGet("/store/{something}", async (HttpContext context, string something) =>
{
    Console.WriteLine(context.Session);
    context.Session.SetString("data", something);
    return "success";
});

// Simulate getting something from the session.
app.MapGet("/get", async (HttpContext context) =>
{
    Console.WriteLine(context.Session);
    return context.Session.GetString("data") ?? "found nothing!";
});

app.Run();