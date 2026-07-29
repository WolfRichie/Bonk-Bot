using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public sealed class BonkLobbyState
{
    [JsonPropertyName("sid")]
    public int SessionId { get; set; }

    [JsonPropertyName("gs")]
    public required BonkLobbyGameSettings GameSettings { get; init; }
}
