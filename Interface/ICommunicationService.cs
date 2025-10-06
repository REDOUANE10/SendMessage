    using MonApiCore.Model;

    namespace MonApiCore.Interface
    {
        public interface ICommunicationService
        {
           Task Send(Message msg);
            IEnumerable<Message> GetHistory();


        }
    }