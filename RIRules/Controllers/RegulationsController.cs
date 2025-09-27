using Microsoft.AspNetCore.Mvc;
using RIRules.Data;
using RIRules.Models;
using RIRules.Services;

namespace RIRules.Controllers
{
    public class RegulationsController : Controller
    {
        private readonly IRegulationsService _svc;
        private readonly AppDbContext _db;
        private readonly ILogger<RegulationsController> _logger;

        public RegulationsController(
            IRegulationsService svc,
            AppDbContext db,
            ILogger<RegulationsController> logger)
        {
            _svc = svc;
            _db = db;
            _logger = logger;
        }

        
        [HttpGet]
        public IActionResult Index()
        {
            
            return View(new RegulationsViewModel
            {
                Type = "active",
                OrganizationId = 108 
            });
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(RegulationsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // validation failed → return same view with errors
                return View(model);
            }

            // If valid, redirect to Search action
            return RedirectToAction("Search", new
            {
                type = model.Type,
                orgId = model.OrganizationId,
                keyword = model.Keyword
            });
        }

        // Actual search execution (calls API & logs)
        [HttpGet]
        public async Task<IActionResult> Search(string type, int orgId, string? keyword)
        {
            var input = new RegulationSearchInput
            {
                Type = type,
                OrganizationId = orgId,
                Keyword = keyword
            };

            try
            {
                // Save search log
                _db.SearchLogs.Add(new SearchLog
                {
                    Type = input.Type,
                    OrganizationId = input.OrganizationId,
                    Keyword = input.Keyword,
                    SearchedAtUtc = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();

                // Perform search
                var results = await _svc.SearchAsync(input);
                var vm = new RegulationsSearchResultVm
                {
                    Input = input,
                    Results = results
                };
                return View("Results", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error during search for OrgId={OrgId}, Type={Type}, Keyword={Keyword}",
                    input.OrganizationId, input.Type, input.Keyword);

                TempData["error"] = "Something went wrong while searching regulations.";
                return RedirectToAction("Index");
            }
        }

        // Save regulation as favorite
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFavorite(FavoriteRegulation fav)
        {
            if (string.IsNullOrWhiteSpace(fav.RegulationId))
            {
                TempData["error"] = "Invalid regulation selected.";
                return RedirectToAction("Index");
            }

            try
            {
                fav.SavedAtUtc = DateTime.UtcNow;
                _db.Favorites.Add(fav);
                await _db.SaveChangesAsync();

                _logger.LogInformation(
                    "Saved favorite RegulationId={RegulationId}, Title={Title}, OrgId={OrgId}",
                    fav.RegulationId, fav.Title, fav.OrganizationId);

                TempData["success"] = "Saved to favorites.";
                return RedirectToAction("Index", "Favorites");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error saving favorite RegulationId={RegulationId}",
                    fav.RegulationId);

                TempData["error"] = "Could not save favorite regulation.";
                return RedirectToAction("Index");
            }
        }
    }
}
