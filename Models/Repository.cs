namespace MeetingApp.Models
{
    public static class Repository
    {
        private static List<UserInfo> _users = new();

        static Repository()
        {
            // Initialize with some dummy data if needed
            _users.Add(new UserInfo {Id=1, Name = "Ali", Email = "c@gmail.com", Phone = "0123456789", WillAttend = true });

            _users.Add(new UserInfo {Id=2, Name = "Veli", Email = "b@gmail.com", Phone = "1234567890", WillAttend = false });

            _users.Add(new UserInfo {Id=3, Name = "Şinasi", Email = "a@gmail.com", Phone = "2345678901", WillAttend = true });
        }

        public static List<UserInfo> Users
        {
            get { return _users; }
        }
        public static void CreateUser(UserInfo user)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
        }
        
        public static UserInfo? GetBtId(int id)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
    }
}

    