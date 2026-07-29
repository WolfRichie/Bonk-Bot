namespace BonkClient.Rooms;

public sealed class RoomService
{
    public RoomPlayer[] Players { get; set; } = [];

    public string? RoomAddress { get; set; }

    public int RoomDatabaseId { get; set; }

    public string? RoomShareLinkBypassCode { get; set; }

    public RoomPlayer? GetPlayerById(int playerId) => Players.FirstOrDefault(predicate: player => player.Id == playerId);
}