using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCAssignment.Models;

namespace MVCAssignment.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        private static readonly List<Books> _book = new()
        {
            new Books { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
            new Books { Id = 2, Title = "To Kill a Mocking bird", Author = "Harper Lee" },
            new Books { Id = 3, Title = "1984", Author = "George Orwell" },
            new Books { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen" },
            new Books { Id = 5, Title = "The Catcher in the Rye", Author = "J.D Salinger" }
        };


        public IActionResult Index()
        {
            return View(_book);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
