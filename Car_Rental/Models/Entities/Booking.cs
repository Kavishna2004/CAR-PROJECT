using Car_Rental.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car_Rental.Models.Entities
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        public int UserID { get; set; }
        public User User { get; set; } = null!;

        [Required]
        public int CarID { get; set; }
        public Car Car { get; set; } = null!;

        public int? DriverID { get; set; }
        public Driver? Driver { get; set; }

        public int? InsuranceID { get; set; }
        public Insurance? Insurance { get; set; }

        public int? DamageReportId { get; set; }
        public ICollection<DamageReport>? DamageReports { get; set; } = new List<DamageReport>();

        public int? DiscountCodeId { get; set; }
        public DiscountCode? DiscountCode { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PickupDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }

        [Required]
        public BookingStatus Status { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        // Navigation
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();


    }
}
