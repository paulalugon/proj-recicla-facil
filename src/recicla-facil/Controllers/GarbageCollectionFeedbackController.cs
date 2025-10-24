using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using recicla_facil.Models;
using Microsoft.AspNetCore.Authorization;

namespace recicla_facil.Controllers
{
    public class GarbageCollectionFeedbackController : Controller
    {
        private readonly AppDbContext _context;

        public GarbageCollectionFeedbackController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: Exibe o formulário para criar um novo feedback
        /// </summary>
        [HttpGet]
        public IActionResult Create(int garbageCollectionId)
        {
            // Verifica se a coleta existe
            var collection = _context.GarbageCollections
                .FirstOrDefault(c => c.Id == garbageCollectionId);

            if (collection == null)
            {
                TempData["Error"] = "Coleta não encontrada.";
                return RedirectToAction("Index", "Collection");
            }

            // Pega o userId da sessão ou usa temporário
            var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

            // Verifica se o usuário já enviou feedback para esta coleta
            var feedbackExists = _context.GarbageCollectionFeedbacks
                .Any(f => f.GarbageCollectionId == garbageCollectionId && f.UserId == userId);

            if (feedbackExists)
            {
                TempData["Message"] = "Você já enviou um feedback para esta coleta.";
                return RedirectToAction("Details", "Collection", new { id = garbageCollectionId });
            }

            // Cria o modelo com o GarbageCollectionId pré-preenchido
            var model = new GarbageCollectionFeedback
            {
                GarbageCollectionId = garbageCollectionId,
                UserId = userId
            };

            return View(model);
        }

        /// <summary>
        /// POST: Processa o formulário de criação de feedback
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GarbageCollectionFeedback model)
        {
            // Pega o userId da sessão ou usa temporário
            var userId = HttpContext.Session.GetInt32("UserId") ?? 1;

            // Remove validação do UserId pois vem do servidor
            ModelState.Remove(nameof(model.UserId));

            // Define o userId no modelo
            model.UserId = userId;

            // Valida se a coleta existe
            var collectionExists = _context.GarbageCollections
                .Any(c => c.Id == model.GarbageCollectionId);

            if (!collectionExists)
            {
                ModelState.AddModelError("", "Coleta não encontrada.");
            }

            // Verifica se já existe feedback deste usuário para esta coleta
            var feedbackExists = _context.GarbageCollectionFeedbacks
                .Any(f => f.GarbageCollectionId == model.GarbageCollectionId && f.UserId == userId);

            if (feedbackExists)
            {
                TempData["Error"] = "Você já enviou um feedback para esta coleta.";
                return RedirectToAction("Details", "Collection", new { id = model.GarbageCollectionId });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.GarbageCollectionFeedbacks.Add(model);
                    _context.SaveChanges();

                    TempData["Success"] = "Feedback registrado com sucesso!";
                    return RedirectToAction("Details", "Collection", new { id = model.GarbageCollectionId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Erro ao salvar feedback: {ex.Message}");
                }
            }

            // Se chegou aqui, algo deu errado - retorna para a view com os erros
            return View(model);
        }

        /// <summary>
        /// GET: Lista todos os feedbacks de uma coleta (opcional - para visualizar feedbacks)
        /// </summary>
        [HttpGet]
        public IActionResult List(int garbageCollectionId)
        {
            var feedbacks = _context.GarbageCollectionFeedbacks
                .Include(f => f.User)
                .Include(f => f.GarbageCollection)
                .Where(f => f.GarbageCollectionId == garbageCollectionId)
                .OrderByDescending(f => f.Id)
                .ToList();

            ViewBag.GarbageCollectionId = garbageCollectionId;
            return View(feedbacks);
        }
    }
}
