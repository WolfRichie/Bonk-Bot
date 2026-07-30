using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public class BonkLobbyState
{
    [JsonPropertyName("sid")] public int SessionId { get; set; }

    [JsonPropertyName("gs")] public required BonkLobbyGameSettings GameSettings { get; init; }
}