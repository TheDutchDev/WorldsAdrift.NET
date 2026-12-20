using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.Transport;

public static class TransportServices
{
    public static IServiceCollection AddWorldTransport(this IServiceCollection services, TransportOptions options) => services
        .AddSingleton(options)
        .AddSingleton<ConnectedClients>()
        .AddSingleton<ClientMessageTranslator>()
        .AddSingleton<IClientGateway, SpatialClientGateway>()
        .AddSingleton<IWorldGate, WorldGate>();
}
