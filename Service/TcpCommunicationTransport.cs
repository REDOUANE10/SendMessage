using System.Net.Sockets;
using System.Text;
using MonApiCore.Model;
using SendMessage.Interface;

namespace MonApiCore.Service
{
    public class TcpCommunicationTransport : ICommunicationTransport
    {
        private readonly string host;
        private readonly int port;

        public TcpCommunicationTransport(string host, int port)
        {
            this.host = host;
            this.port = port;
        }

        public async Task<bool> SendAsync(Message message)
        {
            using var client = new TcpClient();
            await client.ConnectAsync(host, port);
            var stream = client.GetStream();
            var data = Encoding.UTF8.GetBytes(message.Text);
            await stream.WriteAsync(data, 0, data.Length);
            return true;
        }
    }
}