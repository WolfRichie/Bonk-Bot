using Microsoft.Extensions.DependencyInjection;
using BonkClient.Protocol.Lobby;
using BonkClient.Rooms;
using BonkClient.Transport;
using BonkClient.Protocol.Events;

namespace BonkClient;

public static class BonkClientServiceCollectionExtensions
{
    public static IServiceCollection AddBonkClient(this IServiceCollection services, string serverHost)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(serverHost);

        services.AddSingleton<EventMessageRegistry>();
        services.AddSingleton<IBonkLobbyStateProvider, DefaultBonkLobbyStateProvider>();
        services.AddSingleton(implementationFactory: serviceProvider => new SocketIoClientTransport(
            serverHost,
            eventRegistry: serviceProvider.GetRequiredService<EventMessageRegistry>()));
        services.AddSingleton<RoomService>();
        services.AddSingleton<RoomServiceHandler>();
        services.AddSingleton<BonkRoomClient>();
        services.AddSingleton(implementationFactory: serviceProvider => new BonkClient(
            transport: serviceProvider.GetRequiredService<SocketIoClientTransport>(),
            room: serviceProvider.GetRequiredService<BonkRoomClient>(),
            roomServiceHandler: serviceProvider.GetRequiredService<RoomServiceHandler>()));

        return services;
    }
}