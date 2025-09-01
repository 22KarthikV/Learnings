
using ECommerce.Products.API.Data;
using ECommerce.Products.API.Interfaces;
using ECommerce.Products.API.Profile;
using ECommerce.Products.API.Providers;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Products.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ProductsDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default Connection")));
            builder.Services.AddScoped<IProductsProvider, ProductsProvider>();
            builder.Services.AddAutoMapper(typeof(ProductProfile).Assembly);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
