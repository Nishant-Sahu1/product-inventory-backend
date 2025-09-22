namespace ProductInventory.Api.Models
{
    public class ApplicationUser
    {
        public int ApplicationUserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;
        public string Roles { get; set; } = "User"; // CSV roles
        public DateTime CreatedAt { get; set; }
    }
}
