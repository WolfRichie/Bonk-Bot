namespace BonkClient.Protocol.Models;

public sealed class RoomAvatar
{
    [System.Text.Json.Serialization.JsonPropertyName("layers")]
    public IReadOnlyList<object> Layers { get; init; } = [];

    [System.Text.Json.Serialization.JsonPropertyName("bc")]
    public int Bc { get; init; } = 12634675;
}