using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    // api/Auth
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Endpoint for user registration 
        /// </summary>
        /// <param name="registerRequest"></param>
        /// <returns></returns>
        [HttpPost("register")] //api/Auth/register
        public async Task<IActionResult> Register(RegisterRequestDTO registerRequest)
        {
            if (registerRequest == null)
            {
                return BadRequest("Invalid registration data");
            }

            RegisterResponseDTO? response = await _userService.Register(registerRequest);

            if (response == null || response.IsSuccess == false )
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        /// <summary>
        /// Endpoint to Login Users
        /// </summary>
        /// <param name="loginRequest"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult>Login(LoginRequestDTO loginRequest)
        {
            if(loginRequest == null)
            {

                return BadRequest("Invalid data for Login");
                
            }

            AuthenticationResponseDTO? authenticationResponse = await _userService.Login(loginRequest);

            if(authenticationResponse == null || authenticationResponse.Success == false)
            {
                return Unauthorized(authenticationResponse);
            }

            return Ok(authenticationResponse);

        }


    }
}
