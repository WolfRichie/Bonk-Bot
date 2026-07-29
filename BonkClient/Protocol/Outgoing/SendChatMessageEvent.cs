using BonkClient.Events;

namespace BonkClient.Protocol.Outgoing;

internal sealed class SendChatMessageEvent() : MessageEvent(10)
{
    [EventDataIndex(0)] public ChatMessagePayload? Payload { get; init; }
}