using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using OhioLIS_Project.Data;
using OhioLIS_Project.Models;
using System.Diagnostics;

namespace OhioLIS_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Users.ToList());
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateUser(UserDataViewModel userData)
        {
            return View(userData);
        }
        public IActionResult Conformation(UserDataViewModel userData)
        {
            return View(userData);
        }

        public IActionResult UserDataSubmitted(UserDataViewModel userData)
        {
            userData.Id = Guid.NewGuid().ToString();
            userData.Title = userData.Title.Trim();
            userData.FirstName = userData.FirstName.Trim();
            userData.LastName = userData.LastName.Trim();
            if (userData.Hometown != null)
            {
                userData.Hometown = userData.Hometown.Trim();
            }
            return RedirectToAction("Conformation", userData);
        }
        public IActionResult UserDataConfirmed(UserDataViewModel userData)
        {
            _context.Users.Add(userData);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
