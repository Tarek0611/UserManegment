namespace UserManegment
{
    public class UserManager
    {
        private static List<User> _users = new();
        public static List<User> GetUsers()
        {
            return _users;
        }
        public static User GetUsers(int id)
        {
            return _users[id - 1];
        }
        public static void AddUsers(User user)
        {
            _users.Add(user);
        }
        public static void DeleteUsers(int id)
        {
            _users.RemoveAt(id - 1);
        }
    }
}
