using Microsoft.EntityFrameworkCore;
using adam_project.Models;

namespace adam_project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision for prices
            modelBuilder.Entity<Room>()
                .Property(r => r.PricePerNight)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .HasColumnType("decimal(18,2)");

            // Prevent cascading delete on bookings when room is deleted
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data - 6 luxury hotel rooms
            modelBuilder.Entity<Room>().HasData(
                new Room
                {
                    Id = 1,
                    Name = "The Xiang Standard",
                    Description = "A beautifully appointed standard room featuring modern amenities, a plush king-size bed, and city views. Perfect for solo travelers or couples seeking comfort and style.",
                    RoomType = RoomType.Standard,
                    PricePerNight = 89.00m,
                    MaxGuests = 2,
                    ImageUrl = "/images/rooms/standard.jpg",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 2,
                    Name = "The Golden Dragon Deluxe",
                    Description = "Spacious deluxe room with a separate sitting area, premium minibar, rain shower, and panoramic windows overlooking the skyline. Luxury at its finest.",
                    RoomType = RoomType.Deluxe,
                    PricePerNight = 149.00m,
                    MaxGuests = 3,
                    ImageUrl = "/images/rooms/deluxe.jpg",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 3,
                    Name = "The Emperor Suite",
                    Description = "An opulent suite with a living room, dining area, marble bathroom with jacuzzi, and a private balcony. The ultimate indulgence for distinguished guests.",
                    RoomType = RoomType.Suite,
                    PricePerNight = 249.00m,
                    MaxGuests = 4,
                    ImageUrl = "/images/rooms/suite.jpg",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 4,
                    Name = "The Adam Xiang Penthouse",
                    Description = "Our crown jewel — a breathtaking penthouse spanning the entire top floor. Features a rooftop terrace, private cinema, full kitchen, and 360° city views. Named after our visionary founder.",
                    RoomType = RoomType.Penthouse,
                    PricePerNight = 599.00m,
                    MaxGuests = 6,
                    ImageUrl = "/images/rooms/penthouse.jpg",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 5,
                    Name = "The Jade Standard",
                    Description = "A serene retreat with jade-green accents, blackout curtains, ergonomic workspace, and complimentary high-speed Wi-Fi. Ideal for business travelers.",
                    RoomType = RoomType.Standard,
                    PricePerNight = 99.00m,
                    MaxGuests = 2,
                    ImageUrl = "/images/rooms/jade-standard.jpg",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 6,
                    Name = "The Phoenix Deluxe",
                    Description = "Rise in luxury with this fire-themed deluxe room featuring warm copper tones, a freestanding bathtub, Nespresso machine, and ambient mood lighting.",
                    RoomType = RoomType.Deluxe,
                    PricePerNight = 169.00m,
                    MaxGuests = 3,
                    ImageUrl = "/images/rooms/phoenix-deluxe.jpg",
                    IsAvailable = false
                }
            );
        }
    }
}
