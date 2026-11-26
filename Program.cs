// .NET 11 minimal API starter. One service, no database, no auth.
// The one C# 15 feature this template proves: union types (see /union/{n}).

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Read Railway's PORT at runtime; default 8080 when unset (local runs).
// NEVER bake ASPNETCORE_URLS into the Dockerfile: that bakes in 8080 at
// build time and ignores Railway's injected PORT. UseUrls here wins over
// the image's ASPNETCORE_HTTP_PORTS default.
var port = Environment.GetEnvironmentVariable("PORT") is { Length: > 0 } portValue
    && int.TryParse(portValue, out var parsedPort)
    ? parsedPort
    : 8080;
builder.WebHost.UseUrls($"http://*:{port}");

var app = builder.Build();

app.MapOpenApi();

app.MapGet("/", () => Results.Ok(new
{
    name = "dotnet-11-starter",
    version = "11.0.0",
    status = "ok",
    timeUtc = DateTime.UtcNow.ToString("o"),
}));

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/union/{n:int}", (int n) =>
{
    LookupResult result;
    if (n > 0)
    {
        result = new Found(n, $"Found {n}");
    }
    else
    {
        result = new NotFound(n);
    }

    // The switch is exhaustive over the union's case types; the compiler
    // rejects a missing case. That exhaustiveness check is the point.
    return result switch
    {
        Found f => Results.Ok(new { outcome = "found", value = f.Value, message = f.Message }),
        NotFound nf => Results.NotFound(new { outcome = "not-found", value = nf.Value }),
    };
});

app.Run();

// C# 15 union type (Microsoft Learn, "What's new in C# 15"): a value that
// is exactly one of the declared case types, with implicit conversions
// from each case and compiler-checked exhaustive switches.
public record class Found(int Value, string Message);
public record class NotFound(int Value);
public union LookupResult(Found, NotFound);
