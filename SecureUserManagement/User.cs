namespace SecureUserManagement
{
    public class User
    {
        public string Username { get; set; }
        public string HashedPassword { get; set; }
        public User(string username, string hashedPassword)
        {
            Username = username;
            HashedPassword = hashedPassword;
        }
    }
}
