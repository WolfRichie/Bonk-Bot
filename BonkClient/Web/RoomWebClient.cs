namespace BonkClient.Web;

using Models;

public class RoomWebClient : BaseBonkWebClient
{
    public async Task<RoomAddressResponse?> GetRoomAddressAsync(string roomId) =>
        await InvokeAsync<RoomAddressResponse>(HttpMethod.Post, "getroomaddress.php", data: new RoomAddressRequest
        {
            RoomId = roomId
        });
}