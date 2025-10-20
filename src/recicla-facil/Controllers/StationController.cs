using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recicla_facil.Models;
namespace recicla_facil.Controllers
{
    public class StationController : Controller
    {
        private readonly AppDbContext _context;
        public StationController(AppDbContext context) { _context = context; }
        public async Task<IActionResult> Index(string? city, int? materialId)
        {
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");
            var stations = _context.RecyclingStations.Include(s => s.Address).Include(s => s.Organization).Include(s => s.Materials).ThenInclude(m => m.Material).AsQueryable();
            if (!string.IsNullOrEmpty(city)) stations = stations.Where(s => s.Address.City.Contains(city));
            if (materialId.HasValue) stations = stations.Where(s => s.Materials.Any(m => m.MaterialId == materialId));
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(await stations.OrderBy(s => s.Name).ToListAsync());
        }
        public async Task<IActionResult> Details(int id)
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userId = HttpContext.Session.GetInt32("UserId");
            ViewBag.userType = userType;
            var station = await _context.RecyclingStations.Include(s => s.Address).Include(s => s.Organization).ThenInclude(o => o.Owner).Include(s => s.Materials).ThenInclude(m => m.Material).FirstOrDefaultAsync(s => s.Id == id);
            if (station == null) return NotFound();
            ViewBag.IsOwner = userId.HasValue && station.Organization.OwnerId == userId.Value;
            return View(station);
        }
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RecyclingStation station, Address address, int[] selectedMaterials)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            try
            {
                var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
                if (org == null) { ViewBag.Error = "Organização não encontrada"; return View(station); }
                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();
                station.AddressId = address.Id;
                station.OrganizationId = org.Id;
                station.CreatedAt = DateTime.Now;
                station.UpdatedAt = DateTime.Now;
                _context.RecyclingStations.Add(station);
                await _context.SaveChangesAsync();
                if (selectedMaterials != null && selectedMaterials.Length > 0)
                {
                    foreach (var materialId in selectedMaterials)
                    {
                        var stationMaterial = new RecyclingStationMaterial { RecyclingStationId = station.Id, MaterialId = materialId, PointsPerKg = 10.0m };
                        _context.RecyclingStationMaterials.Add(stationMaterial);
                    }
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Erro ao criar ponto: " + ex.Message;
                ViewBag.Materials = await _context.Materials.ToListAsync();
                return View(station);
            }
        }
        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            var station = await _context.RecyclingStations.Include(s => s.Address).Include(s => s.Organization).Include(s => s.Materials).FirstOrDefaultAsync(s => s.Id == id);
            if (station == null) return NotFound();
            if (station.Organization.OwnerId != userId.Value) return RedirectToAction("Index", "Home");
            ViewBag.Materials = await _context.Materials.ToListAsync();
            ViewBag.SelectedMaterials = station.Materials?.Select(m => m.MaterialId).ToArray() ?? Array.Empty<int>();
            return View(station);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, RecyclingStation station, Address address, int[] selectedMaterials)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            try
            {
                var existingStation = await _context.RecyclingStations.Include(s => s.Address).Include(s => s.Organization).Include(s => s.Materials).FirstOrDefaultAsync(s => s.Id == id);
                if (existingStation == null) return NotFound();
                if (existingStation.Organization.OwnerId != userId.Value) return RedirectToAction("Index", "Home");
                existingStation.Name = station.Name;
                existingStation.Phone = station.Phone;
                existingStation.Instructions = station.Instructions;
                existingStation.UpdatedAt = DateTime.Now;
                existingStation.Address.Street = address.Street;
                existingStation.Address.Number = address.Number;
                existingStation.Address.Neighborhood = address.Neighborhood;
                existingStation.Address.City = address.City;
                existingStation.Address.State = address.State;
                existingStation.Address.PostalCode = address.PostalCode;
                var currentMaterials = existingStation.Materials?.ToList() ?? new List<RecyclingStationMaterial>();
                foreach (var mat in currentMaterials) _context.RecyclingStationMaterials.Remove(mat);
                if (selectedMaterials != null && selectedMaterials.Length > 0)
                {
                    foreach (var materialId in selectedMaterials)
                    {
                        var stationMaterial = new RecyclingStationMaterial { RecyclingStationId = existingStation.Id, MaterialId = materialId, PointsPerKg = 10.0m };
                        _context.RecyclingStationMaterials.Add(stationMaterial);
                    }
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ponto de coleta atualizado com sucesso!";
                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Erro ao atualizar ponto: " + ex.Message;
                ViewBag.Materials = await _context.Materials.ToListAsync();
                return View(station);
            }
        }
        public async Task<IActionResult> EditOrganization()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
            if (org == null) return NotFound();
            return View(org);
        }
        [HttpPost]
        public async Task<IActionResult> EditOrganization(Organization organization)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            try
            {
                var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerId == userId.Value);
                if (org == null) return NotFound();
                org.Description = organization.Description;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Descrição atualizada com sucesso!";
                return RedirectToAction("EditOrganization");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Erro ao atualizar descrição: " + ex.Message;
                return View(organization);
            }
        }
    }
}
