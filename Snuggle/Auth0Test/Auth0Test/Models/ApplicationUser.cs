using Microsoft.AspNetCore.Identity;

namespace Auth0Test.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Auth0Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
 