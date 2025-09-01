using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure.Repositories
{
    internal class UserRepository(AppDbContext dbContext) : IUserRepository
    {
        private readonly AppDbContext _dbContext = dbContext;
        private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

        public async Task<ApplicationUser> AddUser(ApplicationUser user)
        {
            // Generate a new GUID for the user
            if (user == null)
            {
                return null;
            }

            var exisitingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email);
            if (exisitingUser == null)
            {
                user.ApplicationUserID = Guid.NewGuid().ToString();
                user.Password = _passwordHasher.HashPassword(user, user.Password);

                await _dbContext.AddAsync(user);

                await _dbContext.SaveChangesAsync();
                return user;

            }

            return null;

        }

        public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
        {

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }
            var user = await _dbContext.Users.FirstOrDefaultAsync(e => e.Email == email);
            if (user == null) return null;
            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);

            return result == PasswordVerificationResult.Success ? user : null;

        }

        /// <summary>
        /// Get All the users from the Database
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ApplicationUser>> GetAllUsers()
        {
            return await _dbContext.Users.ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserByEmail(string? email)
        {
            if(email == null)
            { 
                return null;
            }

            var user = _dbContext.Users.FirstOrDefault(x=> x.Email == email);
            if (user == null) return null;

            return user;
        }
    }
}
