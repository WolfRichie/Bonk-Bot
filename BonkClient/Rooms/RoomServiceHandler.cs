using BonkClient.Protocol.Events;
using BonkClient.Protocol.Incoming;
using BonkClient.Protocol.Lobby;
using BonkClient.Protocol.Outgoing;
using BonkClient.Rooms.Events;
using BonkClient.Transport;

namespace BonkClient.Rooms;

internal class RoomServiceHandler
{
    private readonly IBonkLobbyStateProvider _lobbyStateProvider;
    private readonly BonkRoomClient _roomClient;
    private readonly RoomService _roomService;
    private readonly Lock _sync = new();
    private readonly SocketIoClientTransport _transport;
    private int _lastSessionId;

    public RoomServiceHandler(
        EventMessageRegistry registry,
        RoomService roomService,
        BonkRoomClient roomClient,
        SocketIoClientTransport transport,
        IBonkLobbyStateProvider lobbyStateProvider
    )
    {
        _roomService = roomService;
        _roomClient = roomClient;
        _transport = transport;
        _lobbyStateProvider = lobbyStateProvider;
        registry.RegisterEventMessage<RoomCreatedEvent>(OnRoomCreated);
        registry.RegisterEventMessage<RoomShareLinkEvent>(OnRoomShareLink);

        registry.RegisterEventMessage<PlayerPingUpdateEvent>(OnPlayerPingUpdate);
        registry.RegisterEventMessage<ReadyChangeReceivedEvent>(OnReadyChangeReceived);
        registry.RegisterEventMessage<AllReadyResetReceivedEvent>(AllReadyResetReceived);
        

        registry.RegisterEventMessage<PlayerJoinedEvent>(OnPlayerJoined);
        registry.RegisterEventMessage<PlayerLeftEvent>(OnPlayerLeft);
    }
    private void OnRoomCreated(RoomCreatedEvent message)
    {
        _roomService.Info.RoomAddress = message.RoomAddress;
        Console.WriteLine(value: $"Room created at address: {_roomService.Info.RoomAddress}");
    }

    private void OnRoomShareLink(RoomShareLinkEvent message)
    {
        _roomService.Info.RoomDatabaseId = message.RoomDatabaseId;
        _roomService.Info.RoomShareLinkBypassCode = message.BypassCode;
        Console.WriteLine(value: $"Room DBID: {_roomService.Info.RoomDatabaseId}");
    }

    private void AllReadyResetReceived(AllReadyResetReceivedEvent message)
    {
        lock (_sync)
        {
            foreach (RoomPlayer player in _roomService.Players)
            {
                player.IsReady = false;
            }
        }
    }

    private void OnReadyChangeReceived(ReadyChangeReceivedEvent message)
    {
        lock (_sync)
        {
            RoomPlayer player = _roomService.GetPlayerById(message.PlayerId)!;
            player.IsReady = message.Ready;
        }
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

            player.BindRoom(_roomClient);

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