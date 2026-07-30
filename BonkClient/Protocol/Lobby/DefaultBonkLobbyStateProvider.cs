namespace BonkClient.Protocol.Lobby;

public class DefaultBonkLobbyStateProvider : IBonkLobbyStateProvider
{
    public object CreateLobbyState(int sessionId) =>
        new BonkLobbyState
        {
            SessionId = sessionId,
            GameSettings = new()
            {
                Map = new()
                {
                    Settings = new(),
                    Physics = new(),
                    Metadata = new()
                }
            }
        };
}