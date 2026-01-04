using Microsoft.EntityFrameworkCore;
using olx.Data.Models;

namespace olx.Data
{
    public class OlxDbContext : DbContext
    {
        public DbSet<Ad> Ads { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=OlxDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}