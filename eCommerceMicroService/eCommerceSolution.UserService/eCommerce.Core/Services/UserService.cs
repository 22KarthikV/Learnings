using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Services
{
    internal class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;   
            _mapper = mapper;

        }

        public async Task<AuthenticationResponseDTO?> Login(LoginRequestDTO loginRequest)
        {
            ApplicationUser? user =  await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);

            if(user == null)
            {
                return null;
            }

            return _mapper.Map<AuthenticationResponseDTO>(user) with { Success = true, Token = "Token" };

            /* return new AuthenticationResponseDTO(user.UserID,
                 user.Email, user.UserName, user.Gender, "token", Success: true);*/
        }

        public async Task<RegisterResponseDTO?> Register(RegisterRequestDTO registerRequest)
        {
            //Create a new ApplicationUser object from RegisterRequest
            ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);


            ApplicationUser? registeredUser =  await _userRepository.AddUser(user);
            if(registeredUser == null)
            {
                return new RegisterResponseDTO()
                {
                    Email = registerRequest.Email,
                    UserName = registerRequest.UserName,
                    ResponseMessage = "User already exists",
                    IsSuccess = false

                };
            }

            return _mapper.Map<RegisterResponseDTO>(registeredUser);

            //Return Success response
            /*return new AuthenticationResponseDTO
            (registeredUser.UserID, 
                registeredUser.Email, 
                registeredUser.UserName, 
                registeredUser.Gender, 
                "Successfully registered token ", 
                Success: true
                
             );*/
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsers()
        {
             var users = await _userRepository.GetAllUsers();
            if(users == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<UserDTO>>(users);
            
        }

        public async Task<UserDTO> GetUserByEmail(string email)
        {
            var user = await _userRepository.GetUserByEmail(email);
            if (user == null)
            {
                return null;
            }

            return _mapper.Map<UserDTO>(user);
        }
    }
}
