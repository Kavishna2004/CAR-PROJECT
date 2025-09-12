using Car_Rental.Data;
using Car_Rental.Enum;
using Car_Rental.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Car_Rental.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Dashboard()
        {
            var allCars = _context.Cars.ToList();
            var allBookings = _context.Bookings.ToList();
            var allUsers = _context.Users.ToList();

            int totalCars = allCars.Count;
            int availableCars = allCars.Count(c => c.Status == CarStatus.Available);
            int totalBookings = allBookings.Count;
            int todayBookings = allBookings.Count(b => b.PickupDate.Date == DateTime.Today);
            int activeCustomers = allUsers.Count;
            decimal totalRevenue = allBookings.Where(b => b.Status == BookingStatus.Completed).Sum(b => b.TotalPrice);

            var model = new
            {
                TotalCars = totalCars,
                TotalBookings = totalBookings,
                AvailableCars = availableCars,
                TodayBookings = todayBookings,
                ActiveCustomers = activeCustomers,
                TotalRevenue = totalRevenue
            };

            return View(model); // Dashboard.cshtml
        }

        public IActionResult Review()
        {
            return View();
        }
    }
}
