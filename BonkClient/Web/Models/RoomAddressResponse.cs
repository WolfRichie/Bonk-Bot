namespace BonkClient.Web.Models;

using System.Text.Json.Serialization;

public class RoomAddressResponse
{
    [JsonPropertyName("r")] public required string StatusMessage { get; set; }

    [JsonPropertyName("id")] public required string? Id { get; set; }

    [JsonPropertyName("address")] public required string? Address { get; set; }

    [JsonPropertyName("server")] public required string Server { get; set; } = "b2amsterdam1";

    [JsonPropertyName("e")] public string ErrorCode { get; set; } = string.Empty;
}