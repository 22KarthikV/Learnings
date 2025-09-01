using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MovieBookingApp.Data;
using MovieBookingApp.Services;
using MovieBookingApp.Views;

namespace MovieBookingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var dbContext = services.GetRequiredService<DatabaseContext>();
                dbContext.Database.EnsureCreated();

                var ticketBookingView = services.GetRequiredService<TicketBookingView>();
                ticketBookingView.DisplayMenu();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddDbContext<DatabaseContext>();
                    services.AddScoped<ITicketBookingService, TicketBookingService>();
                    services.AddScoped<TicketBookingView>();
                });
    }
}