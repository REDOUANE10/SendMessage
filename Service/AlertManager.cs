    using MonApiCore.Model;

    namespace MonApiCore.Service
    {
        public class AlertManager
        {
            public void RaiseAlert(Message msg)
            {
                // SFPG: gestion d'urgence et journalisation des alertes
                Console.WriteLine($"[ALERT] {DateTime.UtcNow}: Priorité {msg.Priority} - {msg.Text}");
            }

        }
    }