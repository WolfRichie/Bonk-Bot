using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public sealed class BonkLobbyMapSettings
{
    [JsonPropertyName("re")]
    public bool RespawnOnDeath { get; set; }

    [JsonPropertyName("nc")]
    public bool NoCollision { get; set; }

    [JsonPropertyName("pq")]
    public int PhysicsQuality { get; set; } = 1;

    [JsonPropertyName("gd")]
    public int GridDimension { get; set; } = 25;

    [JsonPropertyName("fl")]
    public bool Flight { get; set; }
}
