using FirebaseAdmin.Auth;
using FirebaseAdmin;
using FirebaseAuthTest.Configuration;
using FirebaseAuthTest.Models;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace FirebaseAuthTest.Services
{
    public class FirebaseAuthService : IFirebaseAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FirebaseSettings _firebaseSettings;
        private readonly FirebaseAuth _firebaseAuth;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public FirebaseAuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOptions<FirebaseSettings> firebaseSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _firebaseSettings = firebaseSettings.Value;

            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(_firebaseSettings.ServiceAccountPath)
                });
            }
            _firebaseAuth = FirebaseAuth.DefaultInstance;
        }

        public async Task<(string token, ApplicationUser user)> RegisterUserAsync(RegisterRequest request)
        {
            // Check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new Exception("User with this email already exists");
            }

            // Create user in Firebase
            var userArgs = new UserRecordArgs
            {
                Email = request.Email,
                Password = request.Password,
                DisplayName = request.Username
            };

            var firebaseUser = await _firebaseAuth.CreateUserAsync(userArgs);

            // Create user in Identity with password
            var user = new ApplicationUser
            {
                UserName = request.Username,
                Email = request.Email,
                FirebaseUid = firebaseUser.Uid
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                // Clean up Firebase user if Identity creation fails
                await _firebaseAuth.DeleteUserAsync(firebaseUser.Uid);
                throw new Exception($"Failed to create user in Identity: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            // Generate custom token
            var token = await _firebaseAuth.CreateCustomTokenAsync(firebaseUser.Uid);
            return (token, user);
        }

        public async Task<(string token, ApplicationUser user)> LoginUserAsync(LoginRequest request)
        {
            // Verify user exists in Identity
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                throw new Exception("Invalid email or password");
            }

            // Verify password
            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);
            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    throw new Exception("Account is locked out");
                }
                throw new Exception("Invalid email or password");
            }

            try
            {
                // Get Firebase user
                var firebaseUser = await _firebaseAuth.GetUserByEmailAsync(request.Email);

                // Generate custom token
                var token = await _firebaseAuth.CreateCustomTokenAsync(firebaseUser.Uid);
                return (token, user);
            }
            catch (FirebaseAuthException)
            {
                throw new Exception("Failed to authenticate with Firebase");
            }
        }

        public async Task<(string token, ApplicationUser user)> AuthenticateWithGoogleAsync(string idToken)
        {
            try
            {
                // Verify the Google ID token with Firebase
                FirebaseToken decodedToken = await _firebaseAuth.VerifyIdTokenAsync(idToken);
                string firebaseUid = decodedToken.Uid;

                // Check if user exists in Identity
                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid);

                if (user == null)
                {
                    // Get the user's info from Firebase
                    UserRecord firebaseUser = await _firebaseAuth.GetUserAsync(firebaseUid);

                    // Create new user in Identity
                    user = new ApplicationUser
                    {
                        UserName = firebaseUser.DisplayName ?? firebaseUser.Email,
                        Email = firebaseUser.Email,
                        FirebaseUid = firebaseUid,
                        EmailConfirmed = firebaseUser.EmailVerified
                    };

                    // Create user in Identity (without password since it's Google auth)
                    var result = await _userManager.CreateAsync(user);
                    if (!result.Succeeded)
                    {
                        throw new Exception($"Failed to create user in Identity: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }

                // Generate custom token for future API requests
                var customToken = await _firebaseAuth.CreateCustomTokenAsync(firebaseUid);
                return (customToken, user);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to authenticate with Google: {ex.Message}");
            }
        }

        public async Task<bool> VerifyTokenAsync(string token)
        {
            try
            {
                var decodedToken = await _firebaseAuth.VerifyIdTokenAsync(token);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
