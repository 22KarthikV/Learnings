using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO
{
    /// <summary>
    /// DTO to handle Authenticaiton response
    /// </summary>
    /// <param name="UserID"></param>
    /// <param name="Email"></param>
    /// <param name="UserName"></param>
    /// <param name="Gender"></param>
    /// <param name="Token"></param>
    /// <param name="Success"></param>
    public record AuthenticationResponseDTO(
        Guid UserID,
        string? Email,
        string? UserName,
        string? Gender,
        string? Token,
        bool Success
    )
    {
        public AuthenticationResponseDTO() : this (default, default, default, default, default, default)
        {

        }
    }
    
}
