using System.Reflection;
using System.Text.Json;

namespace BonkClient.Protocol.Events;

internal static class PacketMapper
{
    public static void MapIndexedData(MessageEvent message)
    {
        foreach (PropertyInfo property in message.GetType().GetProperties(bindingAttr: BindingFlags.Instance | BindingFlags.Public))
        {
            EventDataIndexAttribute? attribute = property.GetCustomAttribute<EventDataIndexAttribute>();
            if (attribute is null || !property.CanWrite || attribute.Index < 0 || attribute.Index >= message.RawData.Count)
            {
                continue;
            }

            object? value = message.RawData[attribute.Index];
            if (value is null)
            {
                continue;
            }

            JsonElement json = value is JsonElement element ? element : JsonSerializer.SerializeToElement(value);

            if (json.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            {
                continue;
            }

            object? mappedValue = JsonSerializer.Deserialize(json, property.PropertyType);
            property.SetValue(message, mappedValue);
        }
    }
}