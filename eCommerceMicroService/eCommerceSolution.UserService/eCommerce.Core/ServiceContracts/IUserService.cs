using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.ServiceContracts
{
    /// <summary>
    /// Interface for user service that contains use cases for users
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Method to handler user login request and returns the Authentication response object that contains status of login
        /// </summary>
        /// <param name="loginRequest"></param>
        /// <returns></returns>
        Task<AuthenticationResponseDTO?> Login(LoginRequestDTO loginRequest);

        /// <summary>
        /// Method to handle user registration and returns the RegistrationRequest object
        /// </summary>
        /// <param name="registerRequest"></param>
        /// <returns></returns>
        Task<RegisterResponseDTO?> Register(RegisterRequestDTO registerRequest);

        Task<IEnumerable<UserDTO>> GetAllUsers();

        Task<UserDTO> GetUserByEmail(string email);

    }
}
