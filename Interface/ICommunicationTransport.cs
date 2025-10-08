using Microsoft.AspNetCore.SignalR;
using MonApiCore.Model;

namespace SendMessage.Interface
{
    public interface ICommunicationTransport
    {
        Task<bool> SendAsync(Message message);
    }
}