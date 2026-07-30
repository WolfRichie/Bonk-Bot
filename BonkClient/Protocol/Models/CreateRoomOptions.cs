namespace BonkClient.Protocol.Models;

public class CreateRoomOptions
{
    public string RoomName { get; init; } = "Example Room";
    public int MaxPlayers { get; init; } = 6;
    public string Password { get; init; } = string.Empty;
    public int DbId { get; init; }
    public bool Guest { get; init; } = true;
    public int MinLevel { get; init; }
    public int MaxLevel { get; init; } = 999;
    public double Latitude { get; init; } = 666.0;
    public double Longitude { get; init; } = 0.1234;
    public string Country { get; init; } = "CN";
    public int Version { get; init; } = 49;
    public int Hidden { get; init; }
    public bool Quick { get; init; }
    public string Mode { get; init; } = "custom";
    public string GuestName { get; init; } = "New Player";
    public string? Token { get; init; }
    public RoomAvatar Avatar { get; init; } = new();
}