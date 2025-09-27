using Microsoft.EntityFrameworkCore;
using RIRules.Models;

namespace RIRules.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FavoriteRegulation> Favorites => Set<FavoriteRegulation>();
        public DbSet<SearchLog> SearchLogs => Set<SearchLog>();
    }
}
