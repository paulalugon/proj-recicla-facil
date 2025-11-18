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
            if (userType == "ONG")
            {
                stations = stations.Where(s => s.Organization.OwnerId == userId.Value);
            }
            if (!string.IsNullOrEmpty(city)) stations = stations.Where(s => s.Address.City.Contains(city));
            if (materialId.HasValue) stations = stations.Where(s => s.Materials.Any(m => m.MaterialId == materialId));
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(await stations.OrderBy(s => s.Name).ToListAsync());
        }
        public async Task<IActionResult> Details(int id)
        {
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;
            var userId = HttpContext.Session.GetInt32("UserId");
            var station = await _context.RecyclingStations.Include(s => s.Address).Include(s => s.Organization).Include(s => s.Materials).ThenInclude(m => m.Material).FirstOrDefaultAsync(s => s.Id == id);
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
                station.Address = null;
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
            var station = await _context.RecyclingStations
                .Include(s => s.Address)
                .Include(s => s.Organization)
                .Include(s => s.Materials)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (station == null) return NotFound();

            if (station.Organization.OwnerId != userId.Value)
            {
                return RedirectToAction("Index", "Home");
            }

            var viewModel = new StationEditViewModel
            {
                Id = station.Id,
                Name = station.Name,
                Phone = station.Phone,
                Instructions = station.Instructions,
                Address = station.Address,
                AllMaterials = await _context.Materials.OrderBy(m => m.Name).ToListAsync(),
                MaterialPoints = station.Materials
                    .ToDictionary(m => m.MaterialId, m => m.PointsPerKg)
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, StationEditViewModel viewModel)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");
            ViewBag.userType = userType;

            if (userId == null || userType != "ONG") return RedirectToAction("Index", "Home");
            if (id != viewModel.Id) return NotFound();

            if (viewModel.MaterialPoints != null)
            {
                var materials = await _context.Materials.ToListAsync();
                foreach (var entry in viewModel.MaterialPoints)
                {
                    if (entry.Value > 999)
                    {
                        var materialName = materials.FirstOrDefault(m => m.Id == entry.Key)?.Name ?? $"ID {entry.Key}";
                        ModelState.AddModelError(string.Empty, $"A pontuação para '{materialName}' não pode exceder 999.");
                    }
                    if (entry.Value <= 0)
                    {
                        var materialName = materials.FirstOrDefault(m => m.Id == entry.Key)?.Name ?? $"ID {entry.Key}";
                        ModelState.AddModelError(string.Empty, $"A pontuação para '{materialName}' não pode ser menor ou igual a 0.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Erro de validação. Por favor, corrija os erros listados.";
                viewModel.AllMaterials = await _context.Materials.OrderBy(m => m.Name).ToListAsync();
                return View(viewModel);
            }

            try
            {
                var existingStation = await _context.RecyclingStations
                    .Include(s => s.Address)
                    .Include(s => s.Organization)
                    .Include(s => s.Materials)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (existingStation == null) return NotFound();

                if (existingStation.Organization.OwnerId != userId.Value) return RedirectToAction("Index", "Home");

                existingStation.Name = viewModel.Name;
                existingStation.Phone = viewModel.Phone;
                existingStation.Instructions = viewModel.Instructions;
                existingStation.UpdatedAt = DateTime.Now;
                existingStation.Address.Street = viewModel.Address.Street;
                existingStation.Address.Number = viewModel.Address.Number;
                existingStation.Address.Neighborhood = viewModel.Address.Neighborhood;
                existingStation.Address.Complement = viewModel.Address.Complement;
                existingStation.Address.State = viewModel.Address.State;
                existingStation.Address.City = viewModel.Address.City;
                existingStation.Address.PostalCode = viewModel.Address.PostalCode;
                existingStation.Address.Latitude = viewModel.Address.Latitude;
                existingStation.Address.Longitude = viewModel.Address.Longitude;

                _context.RecyclingStationMaterials.RemoveRange(existingStation.Materials);

                if (viewModel.MaterialPoints != null)
                {
                    foreach (var materialEntry in viewModel.MaterialPoints)
                    {
                        var materialId = materialEntry.Key;
                        var points = materialEntry.Value;

                        if (points > 0)
                        {
                            var stationMaterial = new RecyclingStationMaterial
                            {
                                RecyclingStationId = existingStation.Id,
                                MaterialId = materialId,
                                PointsPerKg = points
                            };
                            _context.RecyclingStationMaterials.Add(stationMaterial);
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Erro ao atualizar ponto: " + ex.Message;
                viewModel.AllMaterials = await _context.Materials.OrderBy(m => m.Name).ToListAsync();
                return View(viewModel);
            }
        }
    }
}