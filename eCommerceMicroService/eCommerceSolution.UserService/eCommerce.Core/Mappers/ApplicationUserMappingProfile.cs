using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Mappers;

    public class ApplicationUserMappingProfile : Profile
    {
        public ApplicationUserMappingProfile()
        {

            /*CreateMap<ApplicationUser, AuthenticationResponseDTO>().ReverseMap();*/

            CreateMap<ApplicationUser, AuthenticationResponseDTO>()
                .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.ApplicationUserID))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.Success, opt => opt.Ignore())
                .ForMember(dest => dest.Token, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<ApplicationUser, UserDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName));



    }
}

