using Microsoft.EntityFrameworkCore;
using EatswayMini.Web.Models;

namespace Activity5.Data
{
    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public ApplicationDbContext()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CatalogDb;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        public DbSet<CatalogItem> CatalogItems { get; set; }
    }
}