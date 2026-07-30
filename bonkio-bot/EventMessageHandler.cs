using System;
using System.Linq;
using System.Globalization;
using BonkClient.Rooms;
using BonkClientClient = BonkClient.BonkClient;
using BonkClient.Protocol.Events;
using BonkClient.Protocol.Incoming;

public class EventMessageHandler
{
    private readonly BonkClientClient _bonkClient;
    private readonly RoomService _roomService;

    public EventMessageHandler(EventMessageRegistry registry, BonkClientClient bonkClient, RoomService roomService)
    {
        _bonkClient = bonkClient;
        _roomService = roomService;
        registry.RegisterEventMessage<PlayerJoinedEvent>(OnPlayerJoined);
        registry.RegisterEventMessage<ChatMessageReceivedEvent>(OnChatMessage);
    }

    private void OnPlayerJoined(PlayerJoinedEvent evt)
    {
        RoomPlayer? player = _roomService.GetPlayerById(evt.PlayerId);
        string username = player?.Username ?? $"Player {evt.PlayerId}";
        _ = _bonkClient.Room.SendMessageAsync($"Welcome, {username}! Type !help for commands");
    }

    private async void OnChatMessage(ChatMessageReceivedEvent evt)
    {
        RoomPlayer? player = _roomService.GetPlayerById(evt.PlayerId);
        string username = player?.Username ?? $"Player {evt.PlayerId}";
        string message = evt.Message ?? string.Empty;

        if (!message.StartsWith('!'))
        {
            Console.WriteLine($"{username}: {message}");
            return;
        }

        switch (message.Trim().ToLowerInvariant())
        {
            case "!help":
                await _bonkClient.Room.SendMessageAsync("Commands: !help, !players, !ping, !room, !bal <value>");
                break;
            case "!players":
                string players = _roomService.Players.Any()
                    ? string.Join(", ", _roomService.Players.Select(existingPlayer => $"{existingPlayer.Username} ({existingPlayer.Id})"))
                    : "none";
                await _bonkClient.Room.SendMessageAsync($"Players: {players}");
                break;
            case "!ping":
                await _bonkClient.Room.SendMessageAsync($"{username}, your ping is {player?.Ping ?? 0} ms");
                break;
            case "!room":
                await _bonkClient.Room.SendMessageAsync(
                    $"Room {_roomService.Info.RoomDatabaseId} at address {_roomService.Info.RoomAddress}"
                );
                break;
            case {} command when command.StartsWith("!bal ", StringComparison.Ordinal):
                HandleBalanceCommand(message, player, username);
                break;
            default:
                await _bonkClient.Room.SendMessageAsync("Unknown command. Type !help.");
                break;
        }
    }

    private async void HandleBalanceCommand(string message, RoomPlayer? player, string username)
    {
        string[] parts = message.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        try
        {
            if (!float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float balance))
            {
                throw new FormatException("Invalid balance value.");
            }

            await player!.SetBalanceAsync(balance);
            await _bonkClient.Room.SendMessageAsync($"{username} set their balance to {balance}.");
        }
        catch (Exception ex)
        {
            await _bonkClient.Room.SendMessageAsync($"Could not apply balance value: {ex.Message}");
        }
    }
}