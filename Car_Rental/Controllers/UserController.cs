using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Car_Rental.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Hardcoded username and password
            string hardcodedUsername = "admin123";
            string hardcodedPassword = "admin";

            if (username == hardcodedUsername && password == hardcodedPassword)
            {
                // Login success logic here, e.g. set authentication cookie/session

                // For simplicity, redirect to a "Success" page or Home
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                // Login failed - return to login view with error
                ViewBag.ErrorMessage = "Invalid username or password";
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "User");
        }
    }
}
