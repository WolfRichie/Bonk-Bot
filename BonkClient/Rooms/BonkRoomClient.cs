using BonkClient.Protocol.Models;
using BonkClient.Protocol.Outgoing;
using BonkClient.Transport;

namespace BonkClient.Rooms;

public sealed class BonkRoomClient(SocketIoClientTransport transport)
{
    public Task CreateAsync(CreateRoomOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        cancellationToken.ThrowIfCancellationRequested();

        return transport.Emit(webSocketEvent: new CreateRoomEvent
        {
            Payload = CreateRoomPayload.FromOptions(options)
        });
    }

    public Task SendMessageAsync(string message, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        cancellationToken.ThrowIfCancellationRequested();

        return transport.Emit(webSocketEvent: new SendChatMessageEvent
        {
            Payload = new(message)
        });
    }

    public Task SetBalanceAsync(int playerId, double balance, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return transport.Emit(webSocketEvent: new SendBalanceEvent
        {
            Payload = new(playerId, balance)
        });
    }

    public Task KickAsync(int playerId, CancellationToken cancellationToken = default) =>
        BanAsync(playerId, kickOnly: true, cancellationToken);

    public Task BanAsync(int playerId, CancellationToken cancellationToken = default) =>
        BanAsync(playerId, kickOnly: false, cancellationToken);

    private Task BanAsync(int playerId, bool kickOnly, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return transport.Emit(webSocketEvent: new KickBanPlayerEvent
        {
            Payload = new(playerId, kickOnly)
        });
    }
}