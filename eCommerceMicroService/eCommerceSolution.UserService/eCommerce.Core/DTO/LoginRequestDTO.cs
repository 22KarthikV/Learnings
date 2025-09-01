using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO
{
    /// <summary>
    /// DTO to handle Login Request 
    /// </summary>
    /// <param name="Email"></param>
    /// <param name="Password"></param>
    public record LoginRequestDTO
    (
        string? Email , 
        string? Password
    )
    {
        public LoginRequestDTO() : this(default, default)
            
            { }
    }


}

