namespace BonkClient.Protocol.Events;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class EventDataIndexAttribute(int index) : Attribute
{
    public int Index { get; } = index;
}