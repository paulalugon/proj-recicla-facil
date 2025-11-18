using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recicla_facil.Models;
using Microsoft.Extensions.Logging; // Importação necessária para ILogger

namespace recicla_facil.Controllers
{
    // Para IDE0290 (Construtor Primário, C# 12 - OPCIONAL)
    // Se você usa C# 12 e quer uma sintaxe mais concisa para injeção de dependência:
    // public class AuthController(AppDbContext context, ILogger<AuthController> logger) : Controller
    // {
    //     private readonly AppDbContext _context = context;
    //     private readonly ILogger<AuthController> _logger = logger;
    //
    //     // O restante do código da classe viria aqui, sem o construtor explícito abaixo.
    // }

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

                    // CA2254: Logging estruturado
                    _logger.LogInformation("Usuário {UserEmail} logado com sucesso. Tipo: {UserType}", user.Email, user.UserType);

                    // --- REDIRECIONAMENTO CONDICIONAL BASEADO NO TIPO DE USUÁRIO ---
                    if (user.UserType == "ONG")
                    {
                        return RedirectToAction("Index", "Admin"); // ONG vai para Admin/Index
                    }
                    else // PF ou PJ
                    {
                        return RedirectToAction("Index", "Home"); // PF/PJ vai para Home/Index
                    }
                    // ---------------------------------------------------------------
                }

                ViewBag.Error = "Email ou senha incorretos";
                return View();
            }
            catch (Exception ex)
            {
                // CA2254: Logging estruturado
                _logger.LogError(ex, "Erro ao fazer login para o email {UserEmail}", email);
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
                // CA2254: Logging estruturado
                _logger.LogInformation("Iniciando cadastro - UserType: {UserType}, Name: {UserName}, Email: {UserEmail}", user.UserType, user.Name, user.Email);

                // LOG DE DEBUG - DADOS DO ENDEREÇO (CA2254: Logging estruturado)
                _logger.LogInformation("Endereço recebido - CEP: '{PostalCode}', Rua: '{Street}', Número: '{Number}', Bairro: '{Neighborhood}', Cidade: '{City}', Estado: '{State}'",
                                      address.PostalCode, address.Street, address.Number, address.Neighborhood, address.City, address.State);


                // Validações detalhadas
                if (string.IsNullOrEmpty(user.Name))
                {
                    _logger.LogWarning("Nome é obrigatório");
                    ViewBag.Error = "Nome é obrigatório";
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Email))
                {
                    _logger.LogWarning("Email é obrigatório");
                    ViewBag.Error = "Email é obrigatório";
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Password))
                {
                    _logger.LogWarning("Senha é obrigatória");
                    ViewBag.Error = "Senha é obrigatória";
                    return View(user);
                }

                if (user.Password.Length < 8) // Validação de comprimento de senha
                {
                    _logger.LogWarning("Senha deve ter pelo menos 8 caracteres");
                    ViewBag.Error = "A senha deve ter pelo menos 8 caracteres";
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Document)) // Validação de documento
                {
                    _logger.LogWarning("Documento é obrigatório");
                    ViewBag.Error = "Documento é obrigatório";
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Phone)) // Validação de telefone
                {
                    _logger.LogWarning("Telefone é obrigatório");
                    ViewBag.Error = "Telefone é obrigatório";
                    return View(user);
                }

                // Validações de tipo de usuário e documento
                if (user.UserType != "PF" && user.UserType != "PJ" && user.UserType != "ONG") // Agora inclui ONG
                {
                    // CA2254: Logging estruturado
                    _logger.LogWarning("Tipo de usuário inválido: {UserType}", user.UserType);
                    ViewBag.Error = "Tipo de usuário inválido";
                    return View(user);
                }

                if (user.DocumentType != "CPF" && user.DocumentType != "CNPJ")
                {
                    // CA2254: Logging estruturado
                    _logger.LogWarning("Tipo de documento inválido: {DocumentType}", user.DocumentType);
                    ViewBag.Error = "Tipo de documento inválido";
                    return View(user);
                }

                // CA2254: Logging estruturado
                _logger.LogInformation("Validações básicas passaram, verificando duplicatas...");

                // Verificar se email já existe
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    // CA2254: Logging estruturado
                    _logger.LogWarning("Email já existe: {UserEmail}", user.Email);
                    ViewBag.Error = "Este email já está cadastrado";
                    return View(user);
                }

                // Verificar se documento já existe
                var existingDoc = await _context.Users.FirstOrDefaultAsync(u => u.Document == user.Document);
                if (existingDoc != null)
                {
                    // CA2254: Logging estruturado
                    _logger.LogWarning("Documento já existe: {Document}", user.Document);
                    ViewBag.Error = "Este documento já está cadastrado";
                    return View(user);
                }

                // Validações de endereço
                _logger.LogInformation("Verificando endereço...");
                if (string.IsNullOrEmpty(address.PostalCode) ||
                    string.IsNullOrEmpty(address.Street) ||
                    string.IsNullOrEmpty(address.Number) ||
                    string.IsNullOrEmpty(address.Neighborhood) ||
                    string.IsNullOrEmpty(address.City) ||
                    string.IsNullOrEmpty(address.State))
                {
                    _logger.LogWarning("Campos de endereço obrigatórios estão vazios");
                    ViewBag.Error = "Todos os campos de endereço são obrigatórios";
                    return View(user);
                }

                _logger.LogInformation("Salvando endereço...");

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                // CA2254: Logging estruturado
                _logger.LogInformation("Endereço salvo com ID: {AddressId}", address.Id);

                user.AddressId = address.Id;
                user.Address = null;
                user.CreatedAt = DateTime.Now;
                user.UpdatedAt = DateTime.Now;
                user.Points = 0;

                _logger.LogInformation("Salvando usuário...");

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // CA2254: Logging estruturado
                _logger.LogInformation("Usuário salvo com ID: {UserId}", user.Id);

                // Criar organização para PJ e ONG
                if (user.UserType == "PJ" || user.UserType == "ONG")
                {
                    // CA2254: Logging estruturado
                    _logger.LogInformation("Criando organização para {UserType}...", user.UserType);
                    var org = new Organization
                    {
                        Name = user.Name,
                        Description = $"{user.UserType} cadastrada", // Descrição mais específica
                        OwnerId = user.Id
                    };
                    _context.Organizations.Add(org);
                    await _context.SaveChangesAsync();
                    // CA2254: Logging estruturado
                    _logger.LogInformation("Organização criada com ID: {OrganizationId} para {UserType}.", org.Id, user.UserType);
                }

                // CA2254: Logging estruturado
                _logger.LogInformation("Usuário {UserEmail} cadastrado com sucesso", user.Email);
                TempData["Success"] = "Cadastro realizado com sucesso! Faça login para continuar.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                // CA2254: Logging estruturado e detalhes do erro aprimorados
                _logger.LogError(ex, "Erro ao cadastrar usuário {UserEmail}. Mensagem: {ErrorMessage}", user.Email, ex.Message);

                // Capturar inner exception para mais detalhes
                var innerMessage = ex.InnerException?.Message ?? "Sem inner exception";
                // CA2254: Logging estruturado
                _logger.LogError("Detalhes completos do erro ao cadastrar {UserEmail}: Erro: {ErrorMessage} | Inner: {InnerMessage}", user.Email, ex.Message, innerMessage);

                ViewBag.Error = $"Erro interno: {ex.Message} | Inner: {innerMessage}";
                return View(user);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            _logger.LogInformation("Usuário fez logout"); // CA2254: Logging estruturado
            return RedirectToAction("Index", "Home"); // Redireciona para a página Home após logout
        }
    }
}