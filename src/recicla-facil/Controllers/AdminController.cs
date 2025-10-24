using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recicla_facil.Models;
namespace recicla_facil.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context) { _context = context; }
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
            if (org == null) return RedirectToAction("Index", "Home");
            ViewBag.Stations = await _context.RecyclingStations.Where(s => s.OrganizationId == org.Id).CountAsync();
            ViewBag.PendingCollections = await _context.GarbageCollections.Include(c => c.RecyclingStation).Where(c => c.RecyclingStation.OrganizationId == org.Id && c.Status == "PENDING").CountAsync();
            ViewBag.TotalCollections = await _context.GarbageCollections.Include(c => c.RecyclingStation).Where(c => c.RecyclingStation.OrganizationId == org.Id && c.Status == "CONFIRMED").CountAsync();
            ViewBag.TotalWeight = await _context.GarbageCollectionMaterials.Include(m => m.GarbageCollection).ThenInclude(c => c.RecyclingStation).Where(m => m.GarbageCollection.RecyclingStation.OrganizationId == org.Id && m.GarbageCollection.Status == "CONFIRMED").SumAsync(m => m.WeightKg);
            return View();
        }
        public async Task<IActionResult> PendingCollections()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
            if (org == null) return RedirectToAction("Index", "Home");
            var collections = await _context.GarbageCollections.Include(c => c.RecyclingStation).Include(c => c.User).Include(c => c.Materials).ThenInclude(m => m.Material).Where(c => c.RecyclingStation.OrganizationId == org.Id && c.Status == "PENDING").OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(collections);
        }
        [HttpPost]
        public async Task<IActionResult> ConfirmCollection(int id, string? confirmationNote)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            try
            {
                var collection = await _context.GarbageCollections.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
                if (collection == null) return NotFound();
                collection.Status = "CONFIRMED";
                collection.ConfirmationStaffId = userId.Value;
                collection.ConfirmationDate = DateTime.Now;
                collection.ConfirmationNote = confirmationNote;
                collection.User.Points += collection.Points;
                collection.User.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Coleta confirmada com sucesso!";
            }
            catch (Exception ex) { TempData["Error"] = "Erro ao confirmar coleta: " + ex.Message; }
            return RedirectToAction("PendingCollections");
        }
        [HttpPost]
        public async Task<IActionResult> RejectCollection(int id, string? confirmationNote)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            try
            {
                var collection = await _context.GarbageCollections.FindAsync(id);
                if (collection == null) return NotFound();
                collection.Status = "REJECTED";
                collection.ConfirmationStaffId = userId.Value;
                collection.ConfirmationDate = DateTime.Now;
                collection.ConfirmationNote = confirmationNote;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Coleta rejeitada.";
            }
            catch (Exception ex) { TempData["Error"] = "Erro ao rejeitar coleta: " + ex.Message; }
            return RedirectToAction("PendingCollections");
        }
        // Exibe o ranking geral dos recicladores (PF e PJ)
        public async Task<IActionResult> Ranking()
        {
            // Busca os 100 usuários com mais pontos, de forma decrescente
            var topUsers = await _context.Users
                .Where(u => u.UserType == "PF" || u.UserType == "PJ")
                .OrderByDescending(u => u.Points)
                .Take(100)
                .ToListAsync();

            return View(topUsers);
        }
    }
}