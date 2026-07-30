using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Outgoing;

internal class LobbyStateEvent() : MessageEvent(11)
{
    [EventDataIndex(0)] public object? Payload { get; init; }
}