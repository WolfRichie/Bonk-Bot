namespace BonkClient.Rooms;

public class RoomService
{
    public RoomPlayer[] Players { get; set; } = [];

    public RoomInfo Info { get; set; } = new();

    public RoomPlayer? GetPlayerById(int playerId) => Players.FirstOrDefault(predicate: player => player.Id == playerId);
}