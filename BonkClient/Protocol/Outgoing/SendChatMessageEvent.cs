using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Outgoing;

internal class SendChatMessageEvent() : MessageEvent(10)
{
    [EventDataIndex(0)] public ChatMessagePayload? Payload { get; init; }
}