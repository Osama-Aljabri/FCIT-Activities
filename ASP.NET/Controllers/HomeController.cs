using FCITActivities.Models;
using FCITActivities.Data;
using Microsoft.AspNetCore.Mvc;

namespace FCITActivities.Controllers
{
    public class HomeController : Controller
    {
        private readonly FCITActivitiesContext _context;

        public HomeController(FCITActivitiesContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (Request.Cookies["Visitor"] == null)
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(15),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };

                Response.Cookies.Append("Visitor", "Guest", options);
            }

            if (HttpContext.Session.GetString("VisitorId") == null)
            {
                HttpContext.Session.SetString("VisitorId", Guid.NewGuid().ToString());
            }

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult SignUp()
        {

            ViewData["SavedClub"] = Request.Cookies["PreferredClub"];
            ViewData["SessionClub"] = HttpContext.Session.GetString("PreferredClub");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(string email, string club)
        {
            if (email == null || email == "" || club == null || club == "")
            {
                ViewData["FormMessage"] = "Please enter your email and select a club.";
            }
            else
            {
                // Save a real request to SQL Server, without storing passwords.
                ClubRegistration registration = new ClubRegistration
                {
                    Email = email,
                    Club = club
                };

                _context.ClubRegistrations.Add(registration);
                await _context.SaveChangesAsync();

                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(15),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };

                Response.Cookies.Append("PreferredClub", club, options);
                HttpContext.Session.SetString("PreferredClub", club);

                ViewData["FormMessage"] =
                    "Club registration request #" + registration.Id +
                    " was saved to the database for " + email +
                    " (club: " + club + "). This is a club request, not a login account.";
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
