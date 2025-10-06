    namespace MonApiCore.Interface
    {
        public interface IUnitOfWork : IDisposable
        {
            IMessageRepository Messages { get; }
            IUserRepository Users { get; }
            int Complete();

        }

    

    }