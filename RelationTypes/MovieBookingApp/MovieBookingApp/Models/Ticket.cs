public class Ticket
{
    public long TicketId { get; set; }
    public long BookingId { get; set; }
    public Booking Booking { get; set; }
    public int SeatId { get; set; }
    public Seat Seat { get; set; }
}