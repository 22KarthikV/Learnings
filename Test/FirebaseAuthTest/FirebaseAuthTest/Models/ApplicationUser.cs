using Microsoft.AspNetCore.Identity;

namespace FirebaseAuthTest.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirebaseUid { get; set; }
    }
}
