using System.Reflection;

namespace BonkClient.Protocol.Events;

public abstract class MessageEvent(int eventId)
{
    public int EventId { get; } = eventId;

    public IReadOnlyList<object?> RawData { get; internal set; } = [];

    public IEnumerable<object?> GetEmitData() =>
        GetType()
            .GetProperties(bindingAttr: BindingFlags.Instance | BindingFlags.Public)
            .Select(selector: property => (Property: property, Attribute: property.GetCustomAttribute<EventDataIndexAttribute>()))
            .Where(predicate: property => property.Attribute is not null)
            .OrderBy(keySelector: property => property.Attribute!.Index)
            .Select(selector: property => property.Property.GetValue(obj: this));
}