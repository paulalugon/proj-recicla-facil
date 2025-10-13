using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recicla_facil.Models;
namespace recicla_facil.Controllers
{
    public class CollectionController : Controller
    {
        private readonly AppDbContext _context;
        public CollectionController(AppDbContext context) { _context = context; }
        public async Task<IActionResult> Create(int stationId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");
            var station = await _context.RecyclingStations.Include(s => s.Materials).ThenInclude(m => m.Material).FirstOrDefaultAsync(s => s.Id == stationId);
            if (station == null) return NotFound();
            ViewBag.Station = station;
            ViewBag.Materials = station.Materials;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(int stationId, DateTime date, string? note, int[] materialIds, decimal[] weights)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");
            try
            {
                var collection = new GarbageCollection { RecyclingStationId = stationId, UserId = userId.Value, Date = date, Note = note, Status = "PENDING", CreatedAt = DateTime.Now };
                _context.GarbageCollections.Add(collection);
                await _context.SaveChangesAsync();
                int totalPoints = 0;
                for (int i = 0; i < materialIds.Length; i++)
                {
                    if (weights[i] > 0)
                    {
                        var stationMaterial = await _context.RecyclingStationMaterials.FirstOrDefaultAsync(sm => sm.RecyclingStationId == stationId && sm.MaterialId == materialIds[i]);
                        int points = (int)(weights[i] * (stationMaterial?.PointsPerKg ?? 10));
                        var collectionMaterial = new GarbageCollectionMaterial { GarbageCollectionId = collection.Id, MaterialId = materialIds[i], WeightKg = weights[i], Points = points };
                        totalPoints += points;
                        _context.GarbageCollectionMaterials.Add(collectionMaterial);
                    }
                }
                collection.Points = totalPoints;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Coleta registrada com sucesso! Aguarde confirmação da ONG.";
                return RedirectToAction("MyCollections");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Erro ao registrar coleta: " + ex.Message;
                var station = await _context.RecyclingStations.Include(s => s.Materials).ThenInclude(m => m.Material).FirstOrDefaultAsync(s => s.Id == stationId);
                ViewBag.Station = station;
                ViewBag.Materials = station?.Materials;
                return View();
            }
        }

        public async Task<IActionResult> MyCollections()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");

            var userType = HttpContext.Session.GetString("UserType");

            if (userType != "ONG")
            {
                var collections = await _context.GarbageCollections
                    .Include(c => c.RecyclingStation)
                    .Include(c => c.User)
                    .Include(c => c.Materials)
                    .ThenInclude(m => m.Material)
                    .Where(c => c.UserId == userId.Value)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();
                return View(collections);
            }

            var org = await _context.Organizations
                .FirstOrDefaultAsync(o => o.OwnerId == userId.Value);

            if (org == null) return RedirectToAction("Index", "Home");

            var ongCollections = await _context.GarbageCollections
                .Include(c => c.RecyclingStation)
                .Include(c => c.User)
                .Include(c => c.Materials)
                .ThenInclude(m => m.Material)
                .Where(c => c.RecyclingStation.OrganizationId == org.Id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(ongCollections);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");
            var collection = await _context.GarbageCollections.Include(c => c.RecyclingStation).ThenInclude(s => s.Address).Include(c => c.User).Include(c => c.Materials).ThenInclude(m => m.Material).Include(c => c.ConfirmationStaff).FirstOrDefaultAsync(c => c.Id == id);
            if (collection == null) return NotFound();
            return View(collection);
        }
    }
}
