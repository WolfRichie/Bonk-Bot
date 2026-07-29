using BonkClient.Protocol.Lobby;

public sealed class BotLobbyStateProvider : IBonkLobbyStateProvider
{
    public object CreateLobbyState(int sessionId)
    {
        BonkLobbyState state = (BonkLobbyState)new DefaultBonkLobbyStateProvider().CreateLobbyState(sessionId);
        state.GameSettings.TeamLock = true;
        state.GameSettings.Rounds = 999;
        state.GameSettings.TeamsEnabled = true;
        state.GameSettings.GameEngine = "b";
        state.GameSettings.Mode = "sp";
        state.GameSettings.Map.Metadata.Name = "Example Map Name";
        state.GameSettings.Map.Metadata.Author = "Example Author";
        state.GameSettings.Map.Metadata.Mode = "bot";
        return state;
    }
}