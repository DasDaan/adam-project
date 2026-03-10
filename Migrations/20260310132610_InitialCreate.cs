using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace adam_project.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RoomType = table.Column<int>(type: "int", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxGuests = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    GuestName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    GuestEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Description", "ImageUrl", "IsAvailable", "MaxGuests", "Name", "PricePerNight", "RoomType" },
                values: new object[,]
                {
                    { 1, "A beautifully appointed standard room featuring modern amenities, a plush king-size bed, and city views. Perfect for solo travelers or couples seeking comfort and style.", "/images/rooms/standard.jpg", true, 2, "The Xiang Standard", 89.00m, 0 },
                    { 2, "Spacious deluxe room with a separate sitting area, premium minibar, rain shower, and panoramic windows overlooking the skyline. Luxury at its finest.", "/images/rooms/deluxe.jpg", true, 3, "The Golden Dragon Deluxe", 149.00m, 1 },
                    { 3, "An opulent suite with a living room, dining area, marble bathroom with jacuzzi, and a private balcony. The ultimate indulgence for distinguished guests.", "/images/rooms/suite.jpg", true, 4, "The Emperor Suite", 249.00m, 2 },
                    { 4, "Our crown jewel — a breathtaking penthouse spanning the entire top floor. Features a rooftop terrace, private cinema, full kitchen, and 360° city views. Named after our visionary founder.", "/images/rooms/penthouse.jpg", true, 6, "The Adam Xiang Penthouse", 599.00m, 3 },
                    { 5, "A serene retreat with jade-green accents, blackout curtains, ergonomic workspace, and complimentary high-speed Wi-Fi. Ideal for business travelers.", "/images/rooms/jade-standard.jpg", true, 2, "The Jade Standard", 99.00m, 0 },
                    { 6, "Rise in luxury with this fire-themed deluxe room featuring warm copper tones, a freestanding bathtub, Nespresso machine, and ambient mood lighting.", "/images/rooms/phoenix-deluxe.jpg", false, 3, "The Phoenix Deluxe", 169.00m, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}
