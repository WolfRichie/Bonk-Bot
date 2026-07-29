using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public sealed class BonkLobbyMapPhysics
{
    [JsonPropertyName("shapes")]
    public IReadOnlyList<object> Shapes { get; set; } = [];

    [JsonPropertyName("fixtures")]
    public IReadOnlyList<object> Fixtures { get; set; } = [];

    [JsonPropertyName("bodies")]
    public IReadOnlyList<object> Bodies { get; set; } = [];

    [JsonPropertyName("bro")]
    public IReadOnlyList<object> Bro { get; set; } = [];

    [JsonPropertyName("joints")]
    public IReadOnlyList<object> Joints { get; set; } = [];

    [JsonPropertyName("ppm")]
    public int Ppm { get; set; } = 12;
}
