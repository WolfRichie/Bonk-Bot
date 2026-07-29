namespace BonkClient.Web.Models;

using System.Text.Json.Serialization;

public class RoomAddressRequest
{
    [JsonPropertyName("id")] public required string RoomId { get; set; }
}