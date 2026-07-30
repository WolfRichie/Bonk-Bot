using BonkClient;
using BonkClient.Protocol.Lobby;
using Microsoft.Extensions.DependencyInjection;


ServiceCollection services = new();
services.AddBonkClient("b2amsterdam1.bonk.io");
services.AddSingleton<IBonkLobbyStateProvider, BotLobbyStateProvider>();
services.AddSingleton<EventMessageHandler>();

await using ServiceProvider serviceProvider = services.BuildServiceProvider();
_ = serviceProvider.GetRequiredService<EventMessageHandler>();

BonkClient.BonkClient bonkClient = serviceProvider.GetRequiredService<BonkClient.BonkClient>();
await bonkClient.ConnectAsync();
await bonkClient.Room.CreateAsync(options: new()
{
    RoomName = "nets game",
    GuestName = "nets"
});

await Task.Delay(Timeout.InfiniteTimeSpan); 