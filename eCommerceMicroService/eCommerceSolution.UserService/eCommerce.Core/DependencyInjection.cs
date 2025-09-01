using eCommerce.Core.DTO;
using eCommerce.Core.Entites;
using eCommerce.Core.Mappers;
using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Extention Method to add infrastructure services to the dependency injection container
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddCore (this IServiceCollection services )
        {
            // To DO: Add services to the IoC Container
            services.AddTransient<IUserService, UserService>();
            services.AddAutoMapper(typeof(ApplicationUserMappingProfile).Assembly)
                .AddAutoMapper(typeof(RegisterUserMappingProfile).Assembly);

            return services;

        }
    }
}
