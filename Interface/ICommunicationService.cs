    using MonApiCore.Model;

    namespace MonApiCore.Interface
    {
        public interface ICommunicationService
        {
            void Send(Message msg);
            IEnumerable<Message> GetHistory();


        }
    }