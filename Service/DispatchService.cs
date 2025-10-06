using MonApiCore.Model;

namespace MonApiCore.Service
{
    public class DispatchService
    {
         // Envoie un message vers une unité (ex: Pompiers)
        public void SendToUnit(Message msg, Unit unit)
        {
            // Logique d’envoi temps réel, SignalR, SMS, mail, etc.
        }

        public void BroadcastIncident(Incident incident)
        {
            // Notifie toutes les unités concernées
        }
        
    }
}