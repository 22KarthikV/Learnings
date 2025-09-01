using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Entites
{
    /// <summary>
    /// Defines the ApplicationUser class which acts as  Entity Model class
    /// </summary>
    public class ApplicationUser 
    {
        public required string ApplicationUserID { get; set; } 
        public required string Email { get; set; }
        public string? Password { get; set; }
        public string? UserName { get; set; }
        public string? Gender { get; set; }


    }
}
