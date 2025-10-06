namespace MonApiCore.Log
{
    public class Logger
    {
        public void Log(string message)
        {
            // SFPG: journalisation, sécurité renforcée
            Console.WriteLine($"[LOG] {DateTime.UtcNow} : {message}");
        }
    }
}