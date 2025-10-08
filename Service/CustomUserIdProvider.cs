using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using SendMessage.Interface;

namespace SendMessage.Service
{
    public class CustomUserIdProvider : IUserIdProviderTest
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }



    }
}