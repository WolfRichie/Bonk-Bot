using BonkClient.Protocol.Models;

namespace BonkClient.Rooms;

public class RoomPlayer
{
    private BonkRoomClient? _room;

    public required int Id { get; init; }
    public required string PeerId { get; init; }
    public required string Username { get; init; }
    public required bool IsGuest { get; init; }
    public required int Level { get; init; }
    public required int JoinedViaShareLink { get; init; }
    public required RoomAvatar Avatar { get; init; }

    public int Ping { get; set; }
    public bool IsReady { get; set; } = false;

    internal void BindRoom(BonkRoomClient room) => _room = room;

    public Task SetBalanceAsync(double balance)
    {
        BonkRoomClient room = GetRoomClient();
        return room.SetBalanceAsync(player: this, balance);
    }

    public Task KickAsync()
    {
        BonkRoomClient room = GetRoomClient();
        return room.KickAsync(player: this);
    }

    public Task BanAsync()
    {
        BonkRoomClient room = GetRoomClient();
        return room.BanAsync(player: this);
    }

    private BonkRoomClient GetRoomClient() => _room ?? throw new InvalidOperationException("RoomPlayer is not bound to a room client.");
}