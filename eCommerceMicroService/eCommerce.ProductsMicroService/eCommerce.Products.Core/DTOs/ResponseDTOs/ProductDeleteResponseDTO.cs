using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Core.DTOs.ResponseDTOs
{
    public class ProductDeleteResponseDTO
    {
        public string ProductId { get; set; }
        public string? ResponseMessage { get; set; }
    }
}
