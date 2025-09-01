using MovieBookingApp.Services;

namespace MovieBookingApp.Views
{
    public class TicketBookingView
    {
        private readonly ITicketBookingService _ticketBookingService;

        public TicketBookingView(ITicketBookingService ticketBookingService)
        {
            _ticketBookingService = ticketBookingService;
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Movie Booking App ===");
                Console.WriteLine("1. Get Total Income for Theatre");
                Console.WriteLine("2. Get Movies Seen by User in Theatre");
                Console.WriteLine("3. Get Total Tickets Booked by City");
                Console.WriteLine("4. Display Movie Report");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            GetTotalIncomeForTheatre();
                            break;
                        case 2:
                            GetMoviesSeenByUserInTheatre();
                            break;
                        case 3:
                            GetTotalTicketsBookedByCity();
                            break;
                        case 4:
                            DisplayMovieReport();
                            break;
                        case 5:
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private void GetTotalIncomeForTheatre()
        {
            Console.Write("Enter theatre name: ");
            string theatreName = Console.ReadLine();
            double totalIncome = _ticketBookingService.GetTotalIncomeEarnedByTheatre(theatreName);
            Console.WriteLine($"Total income earned by {theatreName}: ${totalIncome:F2}");
        }

        private void GetMoviesSeenByUserInTheatre()
        {
            Console.Write("Enter theatre name: ");
            string theatreName = Console.ReadLine();
            Console.Write("Enter user login name: ");
            string loginName = Console.ReadLine();

            List<string> movies = _ticketBookingService.GetAllMovieNamesSeenByUserInTheatre(theatreName, loginName);

            Console.WriteLine($"Movies seen by {loginName} in {theatreName}:");
            foreach (var movie in movies)
            {
                Console.WriteLine($"- {movie}");
            }
        }

        private void GetTotalTicketsBookedByCity()
        {
            Console.Write("Enter city name: ");
            string cityName = Console.ReadLine();
            int totalTickets = _ticketBookingService.GetTotalNumberOfTicketsBookedByCity(cityName);
            Console.WriteLine($"Total tickets booked in {cityName}: {totalTickets}");
        }

        private void DisplayMovieReport()
        {
            Console.Write("Enter movie name: ");
            string movieName = Console.ReadLine();
            _ticketBookingService.DisplayReport(movieName);
        }
    }
}