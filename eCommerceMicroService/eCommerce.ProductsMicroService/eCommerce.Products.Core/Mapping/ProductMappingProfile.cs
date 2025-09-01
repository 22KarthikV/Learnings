using AutoMapper;
using eCommerce.Products.Core.DTOs.RequestDTOs;
using eCommerce.Products.Core.DTOs.ResponseDTOs;
using eCommerce.Products.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Core.Mapping
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<ProductUpdateRequestDTO, Product>().ReverseMap();
            CreateMap<ProductUpdateResponseDTO, Product>().ReverseMap();
            CreateMap<ProductCreateRequestDTO, Product>().ReverseMap();
            CreateMap<ProductCreateResponseDTO, Product>().ReverseMap();    
            CreateMap<ProductGetResponseDTO, Product>().ReverseMap();
            CreateMap<ProductDeleteResponseDTO, Product>().ReverseMap();
        }
    }
}
