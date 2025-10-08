using Microsoft.AspNetCore.SignalR;

namespace SendMessage.Interface
{
    public interface IUserIdProviderTest
    {
        string? GetUserId(HubConnectionContext connection);
    }
}