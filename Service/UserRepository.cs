    using MonApiCore.Data;
    using MonApiCore.Interface;
    using MonApiCore.Model;

    namespace MonApiCore.Service
    {
        public class UserRepository : IUserRepository
        {
            private readonly TetraDbContext _context;
            public UserRepository(TetraDbContext context) => _context = context;

            public void Add(User user) => _context.Users.Add(user);

            public User GetById(string id) => _context.Users.FirstOrDefault(u => u.Id == id);

            public IEnumerable<User> GetAll() => _context.Users.ToList();

            public void Update(User user)
            {
                var existing = _context.Users.FirstOrDefault(u => u.Id == user.Id);
                if (existing != null)
                {
                    existing.Name = user.Name;
                    existing.Role = user.Role;
                }
            }

            public void Remove(string id)
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                    _context.Users.Remove(user);
            }


        }
    }