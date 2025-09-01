using FirebaseAuthTest.Models;

namespace FirebaseAuthTest.Services
{
    public interface IFirebaseAuthService
    {
        Task<(string token, ApplicationUser user)> RegisterUserAsync(RegisterRequest request);
        Task<(string token, ApplicationUser user)> LoginUserAsync(LoginRequest request);
        Task<bool> VerifyTokenAsync(string token);
        Task<(string token, ApplicationUser user)> AuthenticateWithGoogleAsync(string idToken);
    }
}
