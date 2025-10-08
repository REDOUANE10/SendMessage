using System.IO.Ports;
using System.Text.Json;
using MonApiCore.Model;
using SendMessage.Interface;

namespace MonApiCore.Service
{
    public class RestCommunicationTransport : ICommunicationTransport
    {
        private readonly HttpClient httpClient;
        private readonly string endpoint;

        public RestCommunicationTransport(HttpClient httpClient, string endpoint)
        {
            this.httpClient = httpClient;
            this.endpoint = endpoint;
        }

        public async Task<bool> SendAsync(Message message)
        {
            var json = JsonSerializer.Serialize(message);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(endpoint, content);
            return response.IsSuccessStatusCode;
        }


    }
}