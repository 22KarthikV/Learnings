using eCommerce.Products.Core.Contracts.Repositories;
using eCommerce.Products.Infrastructure.Data;
using eCommerce.Products.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra( this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(configuration.GetConnectionString("default"));
            });

            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
