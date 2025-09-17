using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Functions;

public class Function : IHttpFunction
{
    private readonly ILogger<Function> _logger;

    public Function(ILogger<Function> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(HttpContext context)
    {
        _logger.LogInformation("Productive Life Manager function executed.");
        
        await context.Response.WriteAsync("Hello from Productive Life Manager!");
    }
}