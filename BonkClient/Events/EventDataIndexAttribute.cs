namespace BonkClient.Events;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class EventDataIndexAttribute(int index) : Attribute
{
    public int Index { get; } = index;
}