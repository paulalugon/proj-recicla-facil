using Microsoft.AspNetCore.Mvc;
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

        [HttpPost]
        public IActionResult Create(int garbageCollectionId)
        {
            var userId = 1; // temporário para testes

            var feedbackExists = _context.GarbageCollectionFeedbacks
                .Any(f => f.GarbageCollectionId == garbageCollectionId && f.UserId == userId);

            if (feedbackExists)
            {
                TempData["Message"] = "Você já enviou um feedback para esta coleta.";
                return RedirectToAction("Index", "Collection");
            }

            var model = new GarbageCollectionFeedback
            {
                GarbageCollectionId = garbageCollectionId
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Create(GarbageCollectionFeedback model)
        {
            var userId = 1; // temporário enquanto o login está ativo mas sem claims configuradas

            // Remove a validação antiga (campo vindo vazio do form)
            ModelState.Remove(nameof(model.UserId));

            // Define o valor do usuário antes da validação
            model.UserId = userId;

            if (ModelState.IsValid)
            {
                _context.GarbageCollectionFeedbacks.Add(model);
                _context.SaveChanges();

                TempData["Message"] = "Feedback registrado com sucesso!";
                return RedirectToAction("Index", "Collection");
            }

            // Caso algo falhe, volta pra tela mostrando o erro
            return View(model);
        }
    }
}



