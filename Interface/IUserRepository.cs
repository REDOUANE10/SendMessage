    using MonApiCore.Model;

    namespace MonApiCore.Interface
    {
        public interface IUserRepository
        {
            void Add(User user);
            User GetById(string id);
            IEnumerable<User> GetAll();
            void Update(User user);
            void Remove(string id);
        }
    }