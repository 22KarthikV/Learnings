using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO
{
    public class RegisterResponseDTO
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? ResponseMessage { get; set; }
        public Boolean? IsSuccess { get; set; }


    }
}
