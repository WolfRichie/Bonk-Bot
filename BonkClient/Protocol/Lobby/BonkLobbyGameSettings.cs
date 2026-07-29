using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public sealed class BonkLobbyGameSettings
{
    [JsonPropertyName("map")]
    public required BonkLobbyMap Map { get; init; }

    [JsonPropertyName("gt")]
    public int GameType { get; set; } = 2;

    [JsonPropertyName("wl")]
    public int Rounds { get; set; } = 3;

    [JsonPropertyName("q")]
    public bool Quick { get; set; }

    [JsonPropertyName("tl")]
    public bool TeamLock { get; set; }

    [JsonPropertyName("tea")]
    public bool TeamsEnabled { get; set; }

    [JsonPropertyName("ga")]
    public string GameEngine { get; set; } = "b";

    [JsonPropertyName("mo")]
    public string Mode { get; set; } = "b";

    [JsonPropertyName("bal")]
    public List<object> Balance { get; set; } = [];
}
