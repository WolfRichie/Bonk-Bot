using BonkClient.Protocol.Events;
using BonkClient.Protocol.Models;

namespace BonkClient.Protocol.Incoming;

public class PlayerJoinedEvent() : MessageEvent(4)
{
    [EventDataIndex(0)] public int PlayerId { get; set; }

    [EventDataIndex(1)] public string? PeerId { get; set; }

    [EventDataIndex(2)] public string? Username { get; set; }

    [EventDataIndex(3)] public bool IsGuest { get; set; }

    [EventDataIndex(4)] public int Level { get; set; }

    [EventDataIndex(5)] public int JoinedViaShareLink { get; set; }

    [EventDataIndex(6)] public RoomAvatar? Avatar { get; set; }
}