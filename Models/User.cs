namespace BookStoreApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        // Stored as a hashed password
        // Default to empty string so objects can be initialized and hashed later
        public string PasswordHash { get; set; } = string.Empty;
    }
}
