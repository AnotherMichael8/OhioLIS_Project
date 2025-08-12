using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using OhioLIS_Project.Data;
using OhioLIS_Project.Models;
using System.Diagnostics;

namespace OhioLIS_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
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
            //Checks to see if a user tried to reach the conformation page without imputing any required information. This can be done by the URL
            if (string.IsNullOrWhiteSpace(userData.FirstName) || string.IsNullOrWhiteSpace(userData.LastName) || string.IsNullOrWhiteSpace(userData.Title))
            {
                return RedirectToAction("CreateUser");
            }
            return View(userData);
        }

        public IActionResult UserDataSubmitted(UserDataViewModel userData)
        {
            //Creates completely random ID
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
            //Add the information to the database when users clicks submit on confirm screen
            _context.Users.Add(userData);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //Program provided with .NET
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
