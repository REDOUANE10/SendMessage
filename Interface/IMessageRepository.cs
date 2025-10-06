    using MonApiCore.Model;

    namespace MonApiCore.Interface
    {
        public interface IMessageRepository
        {
            void Add(Message message);
            IEnumerable<Message> GetAll();

        }
    }