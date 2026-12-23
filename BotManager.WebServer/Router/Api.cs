using BotManager.Runtime.Types.Services;
using BotManager.WebServer.Services;

namespace BotManager.WebServer.Router;

public static class Api
{
    public static void UseApi(this IEndpointRouteBuilder routeBuilder)
    {
        var api = routeBuilder.MapGroup("/api");

        api.MapGet("/types", (ITypeService typeService) => typeService.TypeDefinitions());
        api.MapGet("/config", async (IConfigService configService) => await configService.GetConfigAsync());

        api.MapFallback(() => Results.NotFound());
    }
}