using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Mappers
{
    public class RegisterUserMappingProfile : Profile
    {
        public RegisterUserMappingProfile()
        {
            CreateMap<RegisterRequestDTO, ApplicationUser >()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ReverseMap();

            CreateMap<ApplicationUser, RegisterResponseDTO>()
                .ForMember(dest => dest.ResponseMessage, opt => opt.MapFrom(src => "User Registered Successfully"))
                .ForMember(dest => dest.IsSuccess, opt => opt.MapFrom(src => true))
                .ReverseMap();

        }
    }
}
