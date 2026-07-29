using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public sealed class BonkLobbyMap
{
    [JsonPropertyName("v")]
    public int Version { get; set; } = 15;

    [JsonPropertyName("s")]
    public required BonkLobbyMapSettings Settings { get; init; }

    [JsonPropertyName("physics")]
    public required BonkLobbyMapPhysics Physics { get; init; }

    [JsonPropertyName("spawns")]
    public IReadOnlyList<object> Spawns { get; set; } = [];

    [JsonPropertyName("capZones")]
    public IReadOnlyList<object> CaptureZones { get; set; } = [];

    [JsonPropertyName("m")]
    public required BonkLobbyMapMetadata Metadata { get; init; }
}
