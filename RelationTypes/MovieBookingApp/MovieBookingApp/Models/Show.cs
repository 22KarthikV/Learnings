using MovieBookingApp.Models;

public class Show
{
    public int ShowId { get; set; }
    public DateTime ShowTime { get; set; }
    public double Cost { get; set; }
    public long MovieId { get; set; }
    public Movie Movie { get; set; }
    public int ScreenId { get; set; }
    public Screen Screen { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}