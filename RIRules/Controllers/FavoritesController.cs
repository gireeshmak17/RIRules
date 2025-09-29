using Microsoft.AspNetCore.Mvc;
using RIRules.Models;
using RIRules.Services;

namespace RIRules.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly FavoritesStore _favorites;
        private readonly ILogger<FavoritesController> _logger;

        public FavoritesController(FavoritesStore favorites, ILogger<FavoritesController> logger)
        {
            _favorites = favorites;
            _logger = logger;
        }

        // List all favorites
        public IActionResult Index()
        {
            var items = _favorites.GetAll()
                .OrderByDescending(f => f.SavedAtUtc)
                .ToList();

            return View(items);
        }

        // Delete a favorite by RegulationId
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string regulationId)
        {
            var fav = _favorites.GetAll().FirstOrDefault(f => f.RegulationId == regulationId);
            if (fav != null)
            {
                _favorites.Remove(regulationId);

                _logger.LogInformation("Deleted favorite RegulationId={Id}, Title={Title}", fav.RegulationId, fav.Title);
                TempData["success"] = $"Favorite \"{fav.Title}\" deleted successfully.";
            }
            else
            {
                _logger.LogWarning("Attempted to delete non-existent favorite RegulationId={Id}", regulationId);
                TempData["error"] = "Favorite not found.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
