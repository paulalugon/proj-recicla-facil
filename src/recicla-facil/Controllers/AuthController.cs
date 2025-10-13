using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recicla_facil.Models;

namespace recicla_facil.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext context, ILogger<AuthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    ViewBag.Error = "Email e senha são obrigatórios";
                    return View();
                }

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

                if (user != null)
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("UserName", user.Name);
                    HttpContext.Session.SetString("UserType", user.UserType);
                    
                    _logger.LogInformation($"Usuário {user.Email} logado com sucesso");
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "Email ou senha incorretos";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer login");
                ViewBag.Error = "Erro ao fazer login. Tente novamente.";
                return View();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user, Address address)
        {
            try
            {
                if (string.IsNullOrEmpty(user.Name))
                {
                    ViewBag.Error = "Nome é obrigatório";
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Email))
                {
                    ViewBag.Error = "Email é obrigatório";
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Password))
                {
                    ViewBag.Error = "Senha é obrigatória";
                    return View(user);
                }

                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    ViewBag.Error = "Email já cadastrado";
                    return View(user);
                }

                var existingDoc = await _context.Users.FirstOrDefaultAsync(u => u.Document == user.Document);
                if (existingDoc != null)
                {
                    ViewBag.Error = "Documento já cadastrado";
                    return View(user);
                }

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                user.AddressId = address.Id;
                user.CreatedAt = DateTime.Now;
                user.UpdatedAt = DateTime.Now;
                user.Points = 0;
                
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                if (user.UserType == "ONG")
                {
                    var org = new Organization
                    {
                        Name = user.Name,
                        Description = "Organização cadastrada",
                        OwnerId = user.Id
                    };
                    _context.Organizations.Add(org);
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Cadastro realizado com sucesso!";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar");
                ViewBag.Error = $"Erro: {ex.Message}";
                return View(user);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
