namespace MovieBookingApp.Models
{
    public class Theatre
    {
        public int TheatreId { get; set; }
        public string TheatreName { get; set; }
        public List<Screen> Screens { get; set; } = new List<Screen>();
    }
}