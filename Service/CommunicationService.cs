using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.SignalR;
using MonApiCore.Interface;
using MonApiCore.Log;
using MonApiCore.Model;
using MonApiCore.Security;
using System.Collections.Generic;
using System.Threading.Tasks;
using MonApiCore.SinglR;
using SendMessage.Interface;

namespace MonApiCore.Service
{
    public class CommunicationService : ICommunicationService
    {
        private readonly IUnitOfWork _uow;
        private readonly Logger _logger;
        private readonly AlertManager _alertManager;
        private readonly string _sfpgKey;
        private readonly IHubContext<TetraHub> _hubContext;

        private readonly ICommunicationTransport _transport;

     
        public CommunicationService(ICommunicationTransport transport,
            IUnitOfWork uow,
            Logger logger,
            AlertManager alertManager,
            IOptions<SFPGOptions> sfpgOptions,
            IHubContext<TetraHub> hubContext)
        {
            _uow = uow;
            _logger = logger;
            _alertManager = alertManager;
            _sfpgKey = sfpgOptions.Value.Key;
            _hubContext = hubContext;
            _transport = transport;
        }

        public async Task Send(Message msg)
        {
            if (msg.Priority == Priority.Urgent)
                _alertManager.RaiseAlert(msg);

            // Chiffre le contenu du message avant sauvegarde
            msg.Text = SFPGCipher.Encrypt(msg.Text, _sfpgKey);
            _uow.Messages.Add(msg);
            _uow.Complete();
            _logger.Log($"Message chiffré envoyé: {msg.Text}");

            // Notification SignalR en temps réel
            if (msg.Priority == Priority.Urgent)
                await _hubContext.Clients.All.SendAsync("ReceiveUrgentMessage", msg);
            else
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", msg);
        }

        public IEnumerable<Message> GetHistory()
        {
            var messages = _uow.Messages.GetAll();
            // Déchiffre le contenu des messages avant retour
            foreach (var msg in messages)
            {
                msg.Text = SFPGCipher.Decrypt(msg.Text, _sfpgKey);
            }
            return messages;
        }

        // void ICommunicationService.Send(string text)
        // {
        //     var msg = new Message { Text = text, Priority = Priority.Normal };
        //     Send(msg).Wait();
        // }

    }
}