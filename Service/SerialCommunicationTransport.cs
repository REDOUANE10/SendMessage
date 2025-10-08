using System.IO.Ports;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MonApiCore.Interface;
using MonApiCore.Model;
using MonApiCore.Security;
using SendMessage.Interface;

namespace MonApiCore.Service
{
    public class SerialCommunicationTransport : ICommunicationTransport
    {
        private readonly string portName;
        private readonly int baudRate;
        private readonly string _sfpgKey;
        private readonly IUnitOfWork _uow;

        public SerialCommunicationTransport(string portName, int baudRate, IOptions<SFPGOptions> sfpgOptions, IUnitOfWork uow)
        {
            this.portName = portName;
            this.baudRate = baudRate;
            _sfpgKey = sfpgOptions.Value.Key;
            _uow = uow;
        }

        public async Task<bool> SendAsync(Message msg)
        {
            using var serialPort = new SerialPort(portName, baudRate);
            // Chiffre le contenu du message avant sauvegarde
            msg.Text = SFPGCipher.Encrypt(msg.Text, _sfpgKey);
            _uow.Messages.Add(msg);
            _uow.Complete();
          //  ILogger.Log($"Message chiffré envoyé: {msg.Text}");
            serialPort.Open();
            serialPort.WriteLine(msg.Text);
            serialPort.Close();
            return await Task.FromResult(true);
        }

    }
}