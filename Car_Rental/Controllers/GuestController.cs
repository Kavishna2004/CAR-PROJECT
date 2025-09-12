using Car_Rental.Data;
using Car_Rental.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Car_Rental.Controllers
{
    public class GuestController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public GuestController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IActionResult Home()
        {
            var availableCars = dbContext.Cars
            .Where(c => c.Status == CarStatus.Available).ToList();
            return View(availableCars);
        } 

        public IActionResult Register()
        {
            return View();
        } 
    }
}
