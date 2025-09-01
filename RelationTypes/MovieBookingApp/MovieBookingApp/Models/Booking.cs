using MovieBookingApp.Models;

public class Booking
{
    public long BookingId { get; set; }
    public DateTime BookingDate { get; set; }
    public int ShowId { get; set; }
    public Show Show { get; set; }
    public long UserId { get; set; }
    public User User { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}