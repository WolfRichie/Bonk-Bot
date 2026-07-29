using BonkClient.Events;
using BonkClient.Protocol.Lobby;
using BonkClient.Protocol.Outgoing;
using BonkClient.Rooms.Events;
using BonkClient.Transport;

namespace BonkClient.Rooms;

internal sealed class RoomServiceHandler
{
    private readonly IBonkLobbyStateProvider _lobbyStateProvider;
    private readonly RoomService _roomService;
    private readonly object _sync = new();
    private readonly SocketIoClientTransport _transport;
    private int _lastSessionId;

    public RoomServiceHandler(
        EventMessageRegistry registry,
        RoomService roomService,
        SocketIoClientTransport transport,
        IBonkLobbyStateProvider lobbyStateProvider
    )
    {
        _roomService = roomService;
        _transport = transport;
        _lobbyStateProvider = lobbyStateProvider;
        registry.RegisterEventMessage<RoomCreatedEvent>(OnRoomCreated);
        registry.RegisterEventMessage<RoomShareLinkEvent>(OnRoomShareLink);
        registry.RegisterEventMessage<PlayerPingUpdateEvent>(OnPlayerPingUpdate);
        registry.RegisterEventMessage<PlayerJoinedEvent>(OnPlayerJoined);
        registry.RegisterEventMessage<PlayerLeftEvent>(OnPlayerLeft);
    }

    private void OnRoomCreated(RoomCreatedEvent message)
    {
        _roomService.RoomAddress = message.RoomAddress;
        Console.WriteLine($"Room created at address: {_roomService.RoomAddress}");
    }

    private void OnRoomShareLink(RoomShareLinkEvent message)
    {
        _roomService.RoomDatabaseId = message.RoomDatabaseId;
        _roomService.RoomShareLinkBypassCode = message.BypassCode;
        Console.WriteLine($"Room DBID: {_roomService.RoomDatabaseId}");
    }

    private void OnPlayerPingUpdate(PlayerPingUpdateEvent message)
    {
        _ = _transport.Emit(webSocketEvent: new EchoPingRequestEvent
        {
            Payload = new(message.Id)
        });

        lock (_sync)
        {
            foreach ((string playerIdText, int ping) in message.Pings)
            {
                if (!int.TryParse(playerIdText, result: out int playerId))
                {
                    continue;
                }

                RoomPlayer? player = _roomService.GetPlayerById(playerId);

                player?.Ping = ping;
            }
        }
    }

    private void OnPlayerJoined(PlayerJoinedEvent message)
    {
        if (message.PeerId is null || message.Username is null || message.Avatar is null)
        {
            return;
        }

        lock (_sync)
        {
            RoomPlayer player = new()
            {
                Id = message.PlayerId,
                PeerId = message.PeerId,
                Username = message.Username,
                IsGuest = message.IsGuest,
                Level = message.Level,
                JoinedViaShareLink = message.JoinedViaShareLink,
                Avatar = message.Avatar
            };

            _roomService.Players = [.. _roomService.Players.Where(predicate: existingPlayer => existingPlayer.Id != player.Id), player];
            _ = SendLobbyStateAsync(++_lastSessionId);
        }
    }

    private void OnPlayerLeft(PlayerLeftEvent message)
    {
        lock (_sync)
        {
            _roomService.Players = [.. _roomService.Players.Where(predicate: player => player.Id != message.PlayerId)];
        }
    }

    private Task SendLobbyStateAsync(int sessionId) =>
        _transport.Emit(webSocketEvent: new LobbyStateEvent
        {
            Payload = _lobbyStateProvider.CreateLobbyState(sessionId)
        });
}