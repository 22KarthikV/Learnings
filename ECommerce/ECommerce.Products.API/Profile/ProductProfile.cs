using ECommerce.Products.API.Models;
using ECommerce.Products.API.Models.DTO_s;

namespace ECommerce.Products.API.Profile
{
    public class ProductProfile : AutoMapper.Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductsDTO>();
        }
    }
}
