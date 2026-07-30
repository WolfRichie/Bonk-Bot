using BonkClient.Protocol.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BonkClient.Protocol.Incoming;

public class ReadyChangeReceivedEvent() : MessageEvent(20)
{
    [EventDataIndex(0)] public int PlayerId { get; set; }

    [EventDataIndex(1)] public bool Ready { get; set; }
}