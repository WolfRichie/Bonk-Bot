using BonkClient.Events;

namespace BonkClient.Protocol.Outgoing;

internal sealed class LobbyStateEvent() : MessageEvent(11)
{
    [EventDataIndex(0)] public object? Payload { get; init; }
}