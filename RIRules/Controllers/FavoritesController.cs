using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RIRules.Data;

namespace RIRules.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<FavoritesController> _logger;

        public FavoritesController(AppDbContext db, ILogger<FavoritesController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // List all favorites
        public async Task<IActionResult> Index()
        {
            var items = await _db.Favorites
                .OrderByDescending(f => f.SavedAtUtc)
                .ToListAsync();

            return View(items);
        }

        // Delete a favorite
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var fav = await _db.Favorites.FindAsync(id);
            if (fav != null)
            {
                _db.Favorites.Remove(fav);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Deleted favorite with Id={Id}, Title={Title}", fav.Id, fav.Title);
                TempData["success"] = $"Favorite \"{fav.Title}\" deleted successfully.";
            }
            else
            {
                _logger.LogWarning("Attempted to delete non-existent favorite Id={Id}", id);
                TempData["error"] = "Favorite not found.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
