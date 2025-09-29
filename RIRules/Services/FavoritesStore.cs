using RIRules.Models;
using System.Collections.Generic;

namespace RIRules.Services
{
    public class FavoritesStore
    {
        private readonly List<FavoriteRegulation> _favorites = new();

        public List<FavoriteRegulation> GetAll() => _favorites;

        public void Add(FavoriteRegulation fav)
        {
            if (!_favorites.Any(f => f.RegulationId == fav.RegulationId))
            {
                _favorites.Add(fav);
            }
        }

        public void Remove(string regulationId)
        {
            var fav = _favorites.FirstOrDefault(f => f.RegulationId == regulationId);
            if (fav != null)
            {
                _favorites.Remove(fav);
            }
        }
    }
}
