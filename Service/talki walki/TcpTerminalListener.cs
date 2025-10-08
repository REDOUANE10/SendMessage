using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Text;
using MonApiCore.Model;

namespace MonApiCore.Service
{

    public class TcpTerminalListener
    {
        private readonly int _port;
        private readonly string _apiUrl;
        private readonly HttpClient _httpClient = new HttpClient();

        public TcpTerminalListener(int port, string apiUrl)
        {
            _port = port;
            _apiUrl = apiUrl;
        }

        public async Task StartAsync()
        {
            var listener = new TcpListener(IPAddress.Any, _port);
            listener.Start();
            Console.WriteLine($"TCP Listener lancé sur le port {_port}");

            while (true)
            {
                var client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client); // Async, non bloquant
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            {
                var stream = client.GetStream();
                var buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string receivedText = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"Message reçu: {receivedText}");

                // Format attendu: receiverId|text
                var parts = receivedText.Split('|');
                if (parts.Length < 2)
                {
                    Console.WriteLine("Format du message incorrect.");
                    return;
                }
                string receiverId = parts[0];
                string text = parts[1];

                // Construction du POST HTTP vers l'API
                var content = new MultipartFormDataContent();
                content.Add(new StringContent("terminal1"), "SenderId");
                content.Add(new StringContent("TalkieWalkie"), "Sender");
                content.Add(new StringContent(text), "Text");
                content.Add(new StringContent("Normal"), "Priority");
                content.Add(new StringContent(receiverId), "ReceiverId");
                content.Add(new StringContent("text"), "Type");
                content.Add(new StringContent("0"), "IncidentId");

                HttpResponseMessage response = await _httpClient.PostAsync(_apiUrl, content);
                Console.WriteLine($"Réponse API: {response.StatusCode}");

                var reply = Encoding.UTF8.GetBytes("Message transmis\r\n");
                await stream.WriteAsync(reply, 0, reply.Length);
            }
        }
    }
}