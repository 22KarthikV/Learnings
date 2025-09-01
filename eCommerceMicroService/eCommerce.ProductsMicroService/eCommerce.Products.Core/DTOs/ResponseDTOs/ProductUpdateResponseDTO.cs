using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Core.DTOs.ResponseDTOs
{
    public class ProductUpdateResponseDTO
    {
        public string ProductName { get; set; }
        public string? ProductCategory { get; set; }
        public string? ProductDescription { get; set; }

        public int ProductQuantity { get; set; }
        public Boolean InStock { get; set; } 

        public decimal ProductPrice { get; set; }
        public string?  ResponseMessage { get; set; }



    }
}
