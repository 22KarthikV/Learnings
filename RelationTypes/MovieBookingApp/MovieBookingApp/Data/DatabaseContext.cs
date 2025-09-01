using Microsoft.EntityFrameworkCore;
using MovieBookingApp.Models;

namespace MovieBookingApp.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Theatre> Theatres { get; set; }
        public DbSet<Screen> Screens { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Show> Shows { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MovieBookingApp;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationships are now defined in the model classes
            // Theatre - Screen relationship
            modelBuilder.Entity<Theatre>()
                .HasMany(t => t.Screens)
                .WithOne(s => s.Theatre)
                .HasForeignKey(s => s.TheatreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Screen - Seat relationship
            modelBuilder.Entity<Screen>()
                .HasMany(s => s.Seats)
                .WithOne(s => s.Screen)
                .HasForeignKey(s => s.ScreenId)
                .OnDelete(DeleteBehavior.Restrict);

            // Screen - Show relationship
            modelBuilder.Entity<Screen>()
                .HasMany(s => s.Shows)
                .WithOne(s => s.Screen)
                .HasForeignKey(s => s.ScreenId)
                .OnDelete(DeleteBehavior.Restrict);

            // Show - Movie relationship
            modelBuilder.Entity<Show>()
                .HasOne(s => s.Movie)
                .WithMany()
                .HasForeignKey(s => s.MovieId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Address relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Address)
                .WithOne()
                .HasForeignKey<User>(u => u.AddressId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Booking relationship
            modelBuilder.Entity<User>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking - Show relationship
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Show)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ShowId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking - Ticket relationship
            modelBuilder.Entity<Booking>()
                .HasMany(b => b.Tickets)
                .WithOne(t => t.Booking)
                .HasForeignKey(t => t.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - Seat relationship
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Seat)
                .WithMany()
                .HasForeignKey(t => t.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Theatres
            modelBuilder.Entity<Theatre>().HasData(
                new Theatre { TheatreId = 1, TheatreName = "Cinema 1" },
                new Theatre { TheatreId = 2, TheatreName = "Cinema 2" }
            );

            // Screens
            modelBuilder.Entity<Screen>().HasData(
                new Screen { ScreenId = 1, ScreenName = "Screen 1", TheatreId = 1 },
                new Screen { ScreenId = 2, ScreenName = "Screen 2", TheatreId = 1 },
                new Screen { ScreenId = 3, ScreenName = "Screen 1", TheatreId = 2 },
                new Screen { ScreenId = 4, ScreenName = "Screen 2", TheatreId = 2 }
            );

            // Seats
            for (int i = 1; i <= 40; i++)
            {
                modelBuilder.Entity<Seat>().HasData(
                    new Seat { SeatId = i, RowId = (char)('A' + (i - 1) / 10), ScreenId = 1 + (i - 1) / 10 }
                );
            }

            // Movies
            modelBuilder.Entity<Movie>().HasData(
                new Movie { MovieId = 1, MovieName = "Inception" },
                new Movie { MovieId = 2, MovieName = "The Dark Knight" }
            );

            // Shows
            modelBuilder.Entity<Show>().HasData(
                new Show { ShowId = 1, ShowTime = DateTime.Now.AddDays(1), Cost = 10.0, MovieId = 1, ScreenId = 1 },
                new Show { ShowId = 2, ShowTime = DateTime.Now.AddDays(1), Cost = 12.0, MovieId = 2, ScreenId = 2 },
                new Show { ShowId = 3, ShowTime = DateTime.Now.AddDays(2), Cost = 11.0, MovieId = 1, ScreenId = 3 }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, LoginName = "john_doe", FirstName = "John", LastName = "Doe", AddressId = 1 },
                new User { UserId = 2, LoginName = "jane_smith", FirstName = "Jane", LastName = "Smith", AddressId = 2 },
                new User { UserId = 3, LoginName = "bob_johnson", FirstName = "Bob", LastName = "Johnson", AddressId = 3 }
            );

            // Bookings
            modelBuilder.Entity<Booking>().HasData(
                new Booking { BookingId = 1, BookingDate = DateTime.Now, ShowId = 1, UserId = 1 },
                new Booking { BookingId = 2, BookingDate = DateTime.Now, ShowId = 2, UserId = 2 },
                new Booking { BookingId = 3, BookingDate = DateTime.Now, ShowId = 3, UserId = 3 }
            );

            // Tickets
            modelBuilder.Entity<Ticket>().HasData(
                new Ticket { TicketId = 1, BookingId = 1, SeatId = 1 },
                new Ticket { TicketId = 2, BookingId = 1, SeatId = 2 },
                new Ticket { TicketId = 3, BookingId = 2, SeatId = 11 },
                new Ticket { TicketId = 4, BookingId = 3, SeatId = 21 }
            );

            // Addresses
            modelBuilder.Entity<Address>().HasData(
                new Address { AddressId = 1, HouseNo = "123", StreetName = "Main St", City = "New York", State = "NY", PinCode = 10001 },
                new Address { AddressId = 2, HouseNo = "456", StreetName = "Elm St", City = "Los Angeles", State = "CA", PinCode = 90001 },
                new Address { AddressId = 3, HouseNo = "789", StreetName = "Oak St", City = "Chicago", State = "IL", PinCode = 60601 }
            );
        }
    }
}