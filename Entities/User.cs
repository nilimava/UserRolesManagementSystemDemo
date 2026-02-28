namespace Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }

        // Store BCrypt hashed password as string
        public string PasswordHash { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; }
    }
}
