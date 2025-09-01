using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO
{
    /// <summary>
    /// DTO to register new user
    /// </summary>
    /// <param name="UserName"></param>
    /// <param name="Email"></param>
    /// <param name="Password"></param>
    /// <param name="Gender"></param>
    public record RegisterRequestDTO(
        string? UserName,
        string? Email,
        string? Password,
        GenderOptions Gender
    )
    {
        public RegisterRequestDTO() : this(default, default, default, default)
        { }

    }



}
