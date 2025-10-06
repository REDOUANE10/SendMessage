    using System.Security.Cryptography;
    using System.Text;
    using MonApiCore.Data;
    using MonApiCore.Interface;

    namespace MonApiCore.Service
    {
        public class UnitOfWork : IUnitOfWork
        {
            private readonly TetraDbContext _context;
        public IMessageRepository Messages { get; private set; }
        public IUserRepository Users { get; private set; }

        public UnitOfWork(TetraDbContext context)
        {
            _context = context;
            Messages = new MessageRepository(_context);
            Users = new UserRepository(_context);
        }

        public int Complete() => _context.SaveChanges();
        public void Dispose() => _context.Dispose();

        }
    }