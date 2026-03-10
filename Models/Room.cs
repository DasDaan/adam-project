using System.ComponentModel.DataAnnotations;

namespace adam_project.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Room name is required.")]
        [StringLength(100, ErrorMessage = "Room name cannot exceed 100 characters.")]
        [Display(Name = "Room Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Room type is required.")]
        [Display(Name = "Room Type")]
        public RoomType RoomType { get; set; }

        [Required(ErrorMessage = "Price per night is required.")]
        [Range(1, 10000, ErrorMessage = "Price must be between €1 and €10,000.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Price Per Night (€)")]
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Maximum guests is required.")]
        [Range(1, 20, ErrorMessage = "Maximum guests must be between 1 and 20.")]
        [Display(Name = "Max Guests")]
        public int MaxGuests { get; set; }

        [Display(Name = "Image URL")]
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;

        // Navigation property
        public ICollection<Booking>? Bookings { get; set; }
    }
}
