namespace BookPortal.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // "Admin" або "User"
        
        public List<Review> Reviews { get; set; } = new List<Review>();
    }
}