using System.Text.Json.Serialization;
using BonkClient.Protocol.Models;

namespace BonkClient.Protocol.Outgoing;

internal sealed class CreateRoomPayload
{
    [JsonPropertyName("peerID")] public required string PeerId { get; init; }

    [JsonPropertyName("roomName")] public required string RoomName { get; init; }
    [JsonPropertyName("maxPlayers")] public required int MaxPlayers { get; init; }
    [JsonPropertyName("password")] public required string Password { get; init; }

    [JsonPropertyName("dbid")] public required int DbId { get; init; }

    [JsonPropertyName("guest")] public required bool Guest { get; init; }
    [JsonPropertyName("minLevel")] public required int MinLevel { get; init; }
    [JsonPropertyName("maxLevel")] public required int MaxLevel { get; init; }
    [JsonPropertyName("latitude")] public required double Latitude { get; init; }
    [JsonPropertyName("longitude")] public required double Longitude { get; init; }
    [JsonPropertyName("country")] public required string Country { get; init; }
    [JsonPropertyName("version")] public required int Version { get; init; }
    [JsonPropertyName("hidden")] public required int Hidden { get; init; }
    [JsonPropertyName("quick")] public required bool Quick { get; init; }
    [JsonPropertyName("mode")] public required string Mode { get; init; }

    [JsonPropertyName("guestName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GuestName { get; init; }

    [JsonPropertyName("token")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Token { get; init; }

    [JsonPropertyName("avatar")] public required RoomAvatar Avatar { get; init; }

    public static CreateRoomPayload FromOptions(CreateRoomOptions options) =>
        new()
        {
            PeerId = Util.Yeast(),
            RoomName = options.RoomName,
            MaxPlayers = options.MaxPlayers,
            Password = options.Password,
            DbId = options.DbId,
            Guest = options.Guest,
            MinLevel = options.MinLevel,
            MaxLevel = options.MaxLevel,
            Latitude = options.Latitude,
            Longitude = options.Longitude,
            Country = options.Country,
            Version = options.Version,
            Hidden = options.Hidden,
            Quick = options.Quick,
            Mode = options.Mode,
            GuestName = options.Guest ? options.GuestName : null,
            Token = options.Guest ? null : options.Token,
            Avatar = options.Avatar
        };
}