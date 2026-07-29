namespace BonkClient.Protocol.Lobby;

public sealed class DefaultBonkLobbyStateProvider : IBonkLobbyStateProvider
{
    public object CreateLobbyState(int sessionId) => new BonkLobbyState
    {
        SessionId = sessionId,
        GameSettings = new BonkLobbyGameSettings
        {
            Map = new BonkLobbyMap
            {
                Settings = new BonkLobbyMapSettings(),
                Physics = new BonkLobbyMapPhysics(),
                Metadata = new BonkLobbyMapMetadata()
            }
        }
    };
}