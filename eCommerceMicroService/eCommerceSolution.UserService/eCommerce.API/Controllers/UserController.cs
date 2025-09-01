using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Endpoint to get all users
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();
            if (users == null || !users.Any())
            {
                return NotFound("No Users found.");
            }
            return Ok(users);
        }

        /// <summary>
        /// Endpoint to get User by email
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpGet("GetUserByEmail{email}")]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var request = await _userService.GetUserByEmail(email); 
            if (request == null)
            {
                return NotFound("No user is found with the provided email");
            }
            return Ok(request);

            
        }

    }
}
