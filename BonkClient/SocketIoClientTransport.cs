using System.Net.WebSockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using BonkClient.Protocol.Events;
using Websocket.Client;

namespace BonkClient.Transport;

public class SocketIoClientTransport : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly WebsocketClient _client;
    private readonly IDisposable _disconnectionSubscription;
    private readonly EventMessageRegistry _eventRegistry;
    private readonly IDisposable _messageSubscription;
    private readonly IDisposable _reconnectionSubscription;
    private TaskCompletionSource _connected = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public SocketIoClientTransport(string serverHost, EventMessageRegistry eventRegistry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serverHost);

        _eventRegistry = eventRegistry;
        _client = new(url: new(uriString: $"wss://{serverHost}/socket.io/?EIO=3&transport=websocket"));
        _messageSubscription = _client.MessageReceived.Subscribe(OnMessage);
        _reconnectionSubscription = _client.ReconnectionHappened.Subscribe(onNext: _ =>
        {
            _connected = new(TaskCreationOptions.RunContinuationsAsynchronously);
            Console.WriteLine("Connected!");
        });
        _disconnectionSubscription = _client.DisconnectionHappened.Subscribe(onNext: _ => Console.WriteLine("Disconnected!"));
    }

    public void Dispose()
    {
        _messageSubscription.Dispose();
        _reconnectionSubscription.Dispose();
        _disconnectionSubscription.Dispose();
        _client.Dispose();
    }

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _client.Start();
        await _connected.Task.WaitAsync(cancellationToken);
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _client.Stop(WebSocketCloseStatus.NormalClosure, "Disconnect");
    }

    public Task Emit(MessageEvent webSocketEvent)
    {
        ArgumentNullException.ThrowIfNull(webSocketEvent);
        object?[] emitArgs = [webSocketEvent.EventId, .. webSocketEvent.GetEmitData()];
        return Emit(emitArgs);
    }

    public Task Emit(params object?[] data)
    {
        if (data is null || data.Length == 0)
        {
            throw new ArgumentException("Emit requires at least an event name.", paramName: nameof(data));
        }

        string packet = JsonSerializer.Serialize(data, JsonOptions);
        string frame = $"42{packet}";
        Console.WriteLine(value: $">> {frame}");
        _client.Send(frame);
        return Task.CompletedTask;
    }

    private void OnMessage(ResponseMessage message)
    {
        if (message.Text is null)
        {
            return;
        }

        if (message.Text.StartsWith('0'))
        {
            Console.WriteLine(value: $"<< {message.Text}");
            _client.Send("40");
            Console.WriteLine(">> 40");
            return;
        }

        if (message.Text == "40")
        {
            Console.WriteLine(value: $"<< {message.Text}");
            _connected.TrySetResult();
            return;
        }

        if (message.Text == "2")
        {
            _client.Send("3");
            Console.WriteLine(">> 3");
            return;
        }

        if (!message.Text.StartsWith("42", StringComparison.Ordinal))
        {
            Console.WriteLine(value: $"<< {message.Text}");
            return;
        }

        Console.WriteLine(value: $"<< {message.Text}");
        DispatchEventFrame(json: message.Text[2..]);
    }

    private void DispatchEventFrame(string json)
    {
        JsonElement[]? data = JsonSerializer.Deserialize<JsonElement[]>(json, JsonOptions);
        if (data is not { Length: > 0 })
        {
            return;
        }

        int eventId = data[0].ValueKind switch
        {
            JsonValueKind.Number when data[0].TryGetInt32(value: out int numericEventId) => numericEventId,
            JsonValueKind.String when int.TryParse(s: data[0].GetString(), result: out int stringEventId) => stringEventId,
            var _ => -1
        };

        if (eventId < 0)
        {
            return;
        }

        _eventRegistry.Dispatch(eventId, rawData: data.Skip(1).Cast<object?>().ToArray());
    }
}