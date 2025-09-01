using MovieBookingApp.Models;
using MovieBookingApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MovieBookingApp.Services
{
    public class TicketBookingService : ITicketBookingService
    {
        private readonly DatabaseContext _context;

        public TicketBookingService(DatabaseContext context)
        {
            _context = context;
        }

        public double GetTotalIncomeEarnedByTheatre(string theatreName)
        {
            var shows = _context.Shows
                .Include(s => s.Screen)
                .ThenInclude(sc => sc.Theatre)
                .Where(s => s.Screen.Theatre.TheatreName == theatreName)
                .ToList();

            return shows.Sum(s => s.Bookings.Sum(b => b.Tickets.Count * s.Cost));
        }

        public List<string> GetAllMovieNamesSeenByUserInTheatre(string theatreName, string loginName)
        {
            return _context.Bookings
                .Include(b => b.Show)
                .ThenInclude(s => s.Movie)
                .Include(b => b.Show.Screen.Theatre)
                .Include(b => b.User)
                .Where(b => b.User.LoginName == loginName && b.Show.Screen.Theatre.TheatreName == theatreName)
                .Select(b => b.Show.Movie.MovieName)
                .Distinct()
                .ToList();
        }

        public int GetTotalNumberOfTicketsBookedByCity(string cityName)
        {
            return _context.Bookings
                .Include(b => b.User.Address)
                .Where(b => b.User.Address.City == cityName)
                .Sum(b => b.Tickets.Count);
        }

        public void DisplayReport(string movieName)
        {
            var report = _context.Shows
                .Include(s => s.Movie)
                .Include(s => s.Screen.Theatre)
                .Where(s => s.Movie.MovieName == movieName)
                .GroupBy(s => s.Screen.Theatre.TheatreName)
                .Select(g => new
                {
                    TheatreName = g.Key,
                    MovieName = movieName,
                    NumberOfTicketsSold = g.Sum(s => s.Bookings.Sum(b => b.Tickets.Count))
                })
                .ToList();

            Console.WriteLine("-----------------------------------------------------------------------------------------------");
            Console.WriteLine("TheatreName | MovieName | NumberOfTicketsSold");
            Console.WriteLine("-----------------------------------------------------------------------------------------------");

            foreach (var item in report)
            {
                Console.WriteLine($"{item.TheatreName} | {item.MovieName} | {item.NumberOfTicketsSold}");
            }

            Console.WriteLine("-----------------------------------------------------------------------------------------------");
        }
    }
}