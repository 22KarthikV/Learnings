namespace MovieBookingApp.Services
{
    public interface ITicketBookingService
    {
        double GetTotalIncomeEarnedByTheatre(string theatreName);
        List<string> GetAllMovieNamesSeenByUserInTheatre(string theatreName, string loginName);
        int GetTotalNumberOfTicketsBookedByCity(string cityName);
        void DisplayReport(string movieName);
    }
}