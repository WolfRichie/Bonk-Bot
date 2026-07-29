using BonkClient.Protocol.Models;
using BonkClient.Rooms;

namespace BonkClient.Rooms;

public sealed class RoomPlayer
{
    public required int Id { get; init; }
    public required string PeerId { get; init; }
    public required string Username { get; init; }
    public required bool IsGuest { get; init; }
    public required int Level { get; init; }
    public required int JoinedViaShareLink { get; init; }
    public required RoomAvatar Avatar { get; init; }
    public int Ping { get; set; }

    public Task SetBalanceAsync(BonkRoomClient room, double balance)
    {
        ArgumentNullException.ThrowIfNull(room);

        return room.SetBalanceAsync(Id, balance);
    }

    public Task KickAsync(BonkRoomClient room)
    {
        ArgumentNullException.ThrowIfNull(room);

        return room.KickAsync(Id);
    }

    public Task BanAsync(BonkRoomClient room)
    {
        ArgumentNullException.ThrowIfNull(room);

        return room.BanAsync(Id);
    }
}