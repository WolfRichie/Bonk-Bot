using System.Text.Json.Serialization;

namespace BonkClient.Protocol.Lobby;

public sealed class BonkLobbyMapMetadata
{
    [JsonPropertyName("a")]
    public string Author { get; set; } = "riggad";

    [JsonPropertyName("n")]
    public string Name { get; set; } = "Unnamed";

    [JsonPropertyName("dbv")]
    public int DbVersion { get; set; } = 2;

    [JsonPropertyName("dbid")]
    public int DbId { get; set; } = -1;

    [JsonPropertyName("authid")]
    public int AuthId { get; set; } = -1;

    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("rxid")]
    public int RemixMapId { get; set; }

    [JsonPropertyName("rxn")]
    public string RemixName { get; set; } = string.Empty;

    [JsonPropertyName("rxa")]
    public string RemixAuthor { get; set; } = string.Empty;

    [JsonPropertyName("rxdb")]
    public int RemixDatabaseVersion { get; set; } = 1;

    [JsonPropertyName("cr")]
    public IReadOnlyList<object> Credits { get; set; } = [];

    [JsonPropertyName("pub")]
    public bool Published { get; set; }

    [JsonPropertyName("mo")]
    public string Mode { get; set; } = string.Empty;
}
