using Microsoft.AspNetCore.Mvc;
using recicla_facil.Models;
using System.Diagnostics;

namespace recicla_facil.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId != null)
                {
                    var user = _context.Users.Find(userId);
                    if (user != null)
                    {
                        ViewBag.UserName = user.Name;
                        ViewBag.UserPoints = user.Points;
                    }
                }
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro na página inicial");
                return View();
            }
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
