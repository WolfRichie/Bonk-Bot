using BonkClient.Rooms;
using BonkClient.Transport;

namespace BonkClient;

public sealed class BonkClient : IDisposable
{
    private readonly SocketIoClientTransport _transport;

    internal BonkClient(SocketIoClientTransport transport, BonkRoomClient room, RoomServiceHandler roomServiceHandler)
    {
        _transport = transport;
        Room = room;
        _ = roomServiceHandler;
    }

    public BonkRoomClient Room { get; }

    public void Dispose() => _transport.Dispose();

    public Task ConnectAsync(CancellationToken cancellationToken = default) => _transport.ConnectAsync(cancellationToken);

    public Task DisconnectAsync(CancellationToken cancellationToken = default) => _transport.DisconnectAsync(cancellationToken);
}