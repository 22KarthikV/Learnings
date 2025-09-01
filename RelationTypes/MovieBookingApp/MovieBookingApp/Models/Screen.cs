using MovieBookingApp.Models;

public class Screen
{
    public int ScreenId { get; set; }
    public string ScreenName { get; set; }
    public int TheatreId { get; set; }
    public Theatre Theatre { get; set; }
    public List<Seat> Seats { get; set; } = new List<Seat>();
    public List<Show> Shows { get; set; } = new List<Show>();
}
