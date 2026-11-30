using Hotel.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Data
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
        {
        }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RoomType>()
                .HasIndex(rt => rt.Name)
                .IsUnique();
            modelBuilder.Entity<Room>()
                .HasIndex(r => r.Number)
                .IsUnique();
            modelBuilder.Entity<Guest>()
                .HasIndex(g => g.Email)
                .IsUnique();
            modelBuilder.Entity<Booking>()
                .ToTable(t => t.HasCheckConstraint("CK_Booking_Dates", "[CheckIn] < [CheckOut]"));
            //TODO: Egy szobához több foglalás tartozik (különböző időszakokra)

            modelBuilder.Entity<RoomType>()
                .HasMany(rt => rt.Rooms)
                .WithOne(r => r.RoomType)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Room>()
                .HasMany(r => r.Bookings)
                .WithOne(b => b.Room)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Guest>()
                .HasMany(g => g.Bookings)
                .WithOne(b => b.Guest)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Review)
                .WithOne(r => r.Booking)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RoomType>().HasData(
                new RoomType { Id = 1, Name = "Single", Description = "A room for one person", PricePerNight = 50 },
                new RoomType { Id = 2, Name = "Double", Description = "A room for two people", PricePerNight = 80 },
                new RoomType { Id = 3, Name = "Suite", Description = "A luxurious suite", PricePerNight = 150 }
            );
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Number = 101, RoomTypeId = 1 },
                new Room { Id = 2, Number = 102, RoomTypeId = 1 },
                new Room { Id = 3, Number = 201, RoomTypeId = 2 },
                new Room { Id = 4, Number = 202, RoomTypeId = 2 },
                new Room { Id = 5, Number = 301, RoomTypeId = 3 }
            );
            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
                new Guest { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com" },
                new Guest { Id = 3, Name = "Alice Johnson", Email = "alice.johnson@example.com" }
            );
            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, RoomId = 1, GuestId = 1, CheckIn = new DateTime(2024, 6, 1), CheckOut = new DateTime(2024, 6, 5) },
                new Booking { Id = 2, RoomId = 2, GuestId = 2, CheckIn = new DateTime(2024, 6, 10), CheckOut = new DateTime(2024, 6, 15) },
                new Booking { Id = 3, RoomId = 3, GuestId = 3, CheckIn = new DateTime(2024, 6, 20), CheckOut = new DateTime(2024, 6, 25) }
            );
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Great stay!" },
                new Review { Id = 2, BookingId = 3, Rating = 3, Comment = "Average experience." }
            );
        }
    }
}
