namespace BonkClient.Protocol.Lobby;

public interface IBonkLobbyStateProvider
{
    object CreateLobbyState(int sessionId);
}