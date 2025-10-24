using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recicla_facil.Models;
using Microsoft.Extensions.Logging; // Importação necessária para ILogger

namespace recicla_facil.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AdminController> _logger; // Adicionado ILogger

        public AdminController(AppDbContext context, ILogger<AdminController> logger) // ILogger injetado no construtor
        {
            _context = context;
            _logger = logger; // Atribuído ao campo
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("AdminController.Index acessado."); // Logging

            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            // CA2254: Logging estruturado para controle de acesso
            if (userId == null || userType != "ONG")
            {
                _logger.LogWarning("Tentativa de acesso não autorizado à área Admin. UserID: {UserId}, UserType: {UserType}", userId, userType);
                return RedirectToAction("Index", "Home");
            }

            // CA2254: Logging estruturado
            _logger.LogInformation("Usuário ONG {UserId} acessando a dashboard principal.", userId);

            var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
            if (org == null)
            {
                _logger.LogWarning("Organização não encontrada para ONG com UserID: {UserId}", userId);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Stations = await _context.RecyclingStations.Where(s => s.OrganizationId == org.Id).CountAsync();
            ViewBag.PendingCollections = await _context.GarbageCollections.Include(c => c.RecyclingStation).Where(c => c.RecyclingStation.OrganizationId == org.Id && c.Status == "PENDING").CountAsync();
            ViewBag.TotalCollections = await _context.GarbageCollections.Include(c => c.RecyclingStation).Where(c => c.RecyclingStation.OrganizationId == org.Id && c.Status == "CONFIRMED").CountAsync();
            ViewBag.TotalWeight = await _context.GarbageCollectionMaterials.Include(m => m.GarbageCollection).ThenInclude(c => c.RecyclingStation).Where(m => m.GarbageCollection.RecyclingStation.OrganizationId == org.Id && m.GarbageCollection.Status == "CONFIRMED").SumAsync(m => m.WeightKg);

            _logger.LogInformation("Dados da dashboard da ONG {OrgId} carregados com sucesso.", org.Id);
            return View();
        }

        public async Task<IActionResult> PendingCollections()
        {
            _logger.LogInformation("AdminController.PendingCollections acessado."); // Logging

            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            // CA2254: Logging estruturado para controle de acesso
            if (userId == null || userType != "ONG")
            {
                _logger.LogWarning("Tentativa de acesso não autorizado à página de Coletas Pendentes. UserID: {UserId}, UserType: {UserType}", userId, userType);
                return RedirectToAction("Index", "Home");
            }

            // CA2254: Logging estruturado
            _logger.LogInformation("Usuário ONG {UserId} acessando coletas pendentes.", userId);

            var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
            if (org == null)
            {
                _logger.LogWarning("Organização não encontrada para ONG com UserID: {UserId} ao acessar coletas pendentes.", userId);
                return RedirectToAction("Index", "Home");
            }

            var collections = await _context.GarbageCollections
                .Include(c => c.RecyclingStation)
                .Include(c => c.User)
                .Include(c => c.Materials)
                    .ThenInclude(m => m.Material)
                .Where(c => c.RecyclingStation.OrganizationId == org.Id && c.Status == "PENDING")
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("{Count} coletas pendentes encontradas para a ONG {OrgId}.", collections.Count, org.Id);
            return View(collections);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmCollection(int id, string? confirmationNote)
        {
            _logger.LogInformation("Tentativa de confirmar coleta {CollectionId}.", id); // Logging

            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            // CA2254: Logging estruturado para controle de acesso
            if (userId == null || userType != "ONG")
            {
                _logger.LogWarning("Tentativa de confirmação de coleta não autorizada. UserID: {UserId}, UserType: {UserType}", userId, userType);
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var collection = await _context.GarbageCollections.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
                if (collection == null)
                {
                    _logger.LogWarning("Coleta {CollectionId} não encontrada para confirmação por UserID: {UserId}.", id, userId);
                    return NotFound();
                }

                collection.Status = "CONFIRMED";
                collection.ConfirmationStaffId = userId.Value;
                collection.ConfirmationDate = DateTime.Now;
                collection.ConfirmationNote = confirmationNote;
                collection.User.Points += collection.Points; // Adicionando pontos ao usuário
                collection.User.UpdatedAt = DateTime.Now; // Atualizando data do usuário

                await _context.SaveChangesAsync();

                // CA2254: Logging estruturado
                _logger.LogInformation("Coleta {CollectionId} confirmada com sucesso pelo UserID: {ConfirmationStaffId}. Pontos adicionados ao usuário {CollectorUserId}.", id, userId, collection.User.Id);
                TempData["Success"] = "Coleta confirmada com sucesso!";
            }
            catch (Exception ex)
            {
                // CA2254: Logging estruturado
                _logger.LogError(ex, "Erro ao confirmar coleta {CollectionId} pelo UserID: {ConfirmationStaffId}. Mensagem: {ErrorMessage}", id, userId, ex.Message);
                TempData["Error"] = "Erro ao confirmar coleta: " + ex.Message;
            }
            return RedirectToAction("PendingCollections");
        }

        [HttpPost]
        public async Task<IActionResult> RejectCollection(int id, string? confirmationNote)
        {
            _logger.LogInformation("Tentativa de rejeitar coleta {CollectionId}.", id); // Logging

            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            // CA2254: Logging estruturado para controle de acesso
            if (userId == null || userType != "ONG")
            {
                _logger.LogWarning("Tentativa de rejeição de coleta não autorizada. UserID: {UserId}, UserType: {UserType}", userId, userType);
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var collection = await _context.GarbageCollections.FindAsync(id);
                if (collection == null)
                {
                    _logger.LogWarning("Coleta {CollectionId} não encontrada para rejeição por UserID: {UserId}.", id, userId);
                    return NotFound();
                }

                collection.Status = "REJECTED";
                collection.ConfirmationStaffId = userId.Value;
                collection.ConfirmationDate = DateTime.Now;
                collection.ConfirmationNote = confirmationNote;

                await _context.SaveChangesAsync();

                // CA2254: Logging estruturado
                _logger.LogInformation("Coleta {CollectionId} rejeitada pelo UserID: {ConfirmationStaffId}.", id, userId);
                TempData["Success"] = "Coleta rejeitada.";
            }
            catch (Exception ex)
            {
                // CA2254: Logging estruturado
                _logger.LogError(ex, "Erro ao rejeitar coleta {CollectionId} pelo UserID: {ConfirmationStaffId}. Mensagem: {ErrorMessage}", id, userId, ex.Message);
                TempData["Error"] = "Erro ao rejeitar coleta: " + ex.Message;
            }
            return RedirectToAction("PendingCollections");
        }

        public async Task<IActionResult> Ranking()
        {
            _logger.LogInformation("AdminController.Ranking acessado."); // Logging

            // Acesso ao ranking não requer UserType "ONG" no controller, mas pode ser restringido na View se necessário
            var users = await _context.Users
                .Where(u => u.UserType == "PF" || u.UserType == "PJ")
                .OrderByDescending(u => u.Points)
                .Take(100)
                .ToListAsync();

            _logger.LogInformation("{Count} usuários carregados para a página de Ranking.", users.Count);
            return View(users);
        }
    }
}
