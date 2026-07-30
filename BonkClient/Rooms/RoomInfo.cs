namespace BonkClient.Rooms;

public record RoomInfo
{
    public string? RoomAddress { get; set; }

    public int RoomDatabaseId { get; set; }

    public string? RoomShareLinkBypassCode { get; set; }
}