    using MonApiCore.Data;
    using MonApiCore.Interface;
    using MonApiCore.Model;

    namespace MonApiCore.Service
    {
        public class MessageRepository: IMessageRepository
        {
            private readonly TetraDbContext _context;
            public MessageRepository(TetraDbContext context) => _context = context;
            public void Add(Message message) => _context.Messages.Add(message);
            public IEnumerable<Message> GetAll() => _context.Messages.ToList();

        }
    }