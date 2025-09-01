using Auth0Test.Data;
using Auth0Test.Models;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;

namespace Auth0Test.Services
{
    public interface IAuthService
    {
        Task<TokenResponse> GetAccessTokenAsync();
        Task<TokenResponse> LoginAsync(AuthRequest request);
        Task<TokenResponse> RegisterAsync(RegisterRequest request);
        Task<bool> ValidateUserExistsAsync(string email);
    }
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthSettings _settings;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public AuthService(
            HttpClient httpClient,
            IConfiguration configuration,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _httpClient = httpClient;
            _settings = configuration.GetSection("Auth0").Get<AuthSettings>()!;
            _userManager = userManager;
            _context = context;
        }

        public async Task<TokenResponse> GetAccessTokenAsync()
        {
            var parameters = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", _settings.ClientId },
            { "client_secret", _settings.ClientSecret },
            { "audience", _settings.Audience }
        };

            var tokenEndpoint = $"https://{_settings.Domain}/oauth/token";
            var response = await _httpClient.PostAsync(tokenEndpoint,
                new FormUrlEncodedContent(parameters));

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TokenResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }

        public async Task<TokenResponse> LoginAsync(AuthRequest request)
        {
            var parameters = new Dictionary<string, string>
        {
            { "grant_type", "password" },
            { "username", request.Email },
            { "password", request.Password },
            { "client_id", _settings.ClientId },
            { "client_secret", _settings.ClientSecret },
            { "audience", _settings.Audience },
            { "scope", "openid profile email" }
        };

            var tokenEndpoint = $"https://{_settings.Domain}/oauth/token";
            var response = await _httpClient.PostAsync(tokenEndpoint,
                new FormUrlEncodedContent(parameters));

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TokenResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }

        public async Task<TokenResponse> RegisterAsync(RegisterRequest request)
        {
            // Check if user exists
            if (await ValidateUserExistsAsync(request.Email))
            {
                throw new Exception("User already exists");
            }

            // Create user in Auth0
            var auth0User = await CreateAuth0UserAsync(request);

            // Create user in local database
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                Auth0Id = auth0User.UserId,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            // Assign default role
            await _userManager.AddToRoleAsync(user, "User");

            // Return access token
            return await LoginAsync(new AuthRequest
            {
                Email = request.Email,
                Password = request.Password
            });
        }

        public async Task<bool> ValidateUserExistsAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) != null;
        }

        private async Task<Auth0UserResponse> CreateAuth0UserAsync(RegisterRequest request)
        {
            var payload = new
            {
                email = request.Email,
                password = request.Password,
                connection = "Username-Password-Authentication",
                given_name = request.FirstName,
                family_name = request.LastName
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"https://{_settings.Domain}/api/v2/users",
                payload);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Auth0UserResponse>()
                ?? throw new Exception("Failed to create Auth0 user");
        }
    }
}
