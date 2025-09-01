using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStore.Domain.Models.DTOs
{
    public class ProductDTO
    {
        public int ProductId { get; set; }

        [Required]
        public string? ProductName { get; set; }

        [Range(0.01, 1000)]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
    }
}
