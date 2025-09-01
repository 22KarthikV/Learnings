using MovieBookingApp.Models;

public class User
{
    public long UserId { get; set; }
    public string LoginName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public long AddressId { get; set; }
    public Address Address { get; set; }
    public List<Booking> Bookings { get; set; } = new List<Booking>();
}