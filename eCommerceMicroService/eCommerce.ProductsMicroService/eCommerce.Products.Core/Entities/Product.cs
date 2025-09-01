using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Core.Entities
{
    public class Product
    {

        public required string ProductId { get; set; } = Guid.NewGuid().ToString();
        public required string ProductName { get; set; }
        
        public string? ProductCategory { get; set; }
        public string? ProductDescription { get; set; }

        public int ProductQuantity { get; set; }
        public Boolean InStock { get; set; } = true;

        public decimal ProductPrice { get; set; } = decimal.Zero;
        

    }
}
