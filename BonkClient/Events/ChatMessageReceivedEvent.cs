using BonkClient.Events;

public sealed class ChatMessageReceivedEvent() : MessageEvent(20)
{
    [EventDataIndex(0)] public int PlayerId { get; set; }

    [EventDataIndex(1)] public string? Message { get; set; }
}