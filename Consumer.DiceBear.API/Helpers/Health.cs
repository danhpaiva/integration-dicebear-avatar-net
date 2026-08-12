using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;

namespace Consumer.DiceBear.API.Helpers;

public static class Health
{
    public static HealthCheckOptions HealthCheckOptions(this IWebHostEnvironment env)
    {
        var options = new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                await JsonSerializer.SerializeAsync(context.Response.Body, new { Status = report.Status.ToString(), API = "API", Ambiente = env.EnvironmentName },
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            }
        };
        return options;
    }
}