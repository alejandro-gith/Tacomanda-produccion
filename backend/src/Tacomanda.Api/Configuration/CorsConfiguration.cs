using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;

namespace Tacomanda.Api.Configuration;

public sealed class CorsConfiguration(IConfiguration configuration)
    : IConfigureOptions<CorsOptions>
{
    public void Configure(CorsOptions options)
    {
        List<string> origins =
        [
            "http://localhost:4200",
            "http://127.0.0.1:4200"
        ];

        string? frontendUrl = configuration["Cors:FrontendUrl"];
        if (!string.IsNullOrWhiteSpace(frontendUrl))
            origins.Add(frontendUrl.TrimEnd('/'));

        options.AddDefaultPolicy(
            new CorsPolicyBuilder()
                .WithOrigins(origins.ToArray())
                .AllowAnyHeader()
                .AllowAnyMethod()
                .Build());
    }
}