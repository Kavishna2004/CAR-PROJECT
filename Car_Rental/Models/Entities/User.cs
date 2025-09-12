using Car_Rental.Attribute;
using Car_Rental.Enum;
using System.ComponentModel.DataAnnotations;

namespace Car_Rental.Models.Entities
{
    public class User
    {

        [Key]
        public int UserID { get; set; }

        [Required(ErrorMessage = "பயனர்பெயர் தேவை")]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "மின்னஞ்சல் தேவை")]
        [EmailAddress(ErrorMessage = "சரியான மின்னஞ்சல் முகவரியை உள்ளிடவும்")]
        [CustomEmail(ErrorMessage = "மின்னஞ்சலில் @, எழுத்துகள்/எண்கள், .com/.in இருக்க வேண்டும்")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "கடவுச்சொல் தேவை")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = null!;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = null!;

        [Required]
        public string Address { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string DriverLicenseNumber { get; set; } = null!;

        [Required]
        public DateTime LicenseExpiryDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(12, MinimumLength = 10)]
        public string NIC { get; set; } = null!;

        [Required]
        public UserRole UserType { get; set; }

        // Navigation
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
