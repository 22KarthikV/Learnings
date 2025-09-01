using eCommerce.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.RepositoryContracts
{
    /// <summary>
    /// Interface to define Tasks for User
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Method to add user to data store and return the added user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<ApplicationUser> AddUser(ApplicationUser user);
        
        /// <summary>
        /// Return the user by email and password
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password);

        Task<ApplicationUser?> GetUserByEmail(string? email);

        Task<IEnumerable<ApplicationUser>> GetAllUsers();
    }
}
