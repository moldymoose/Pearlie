using Microsoft.EntityFrameworkCore;
using Pearlie.Models;

namespace Pearlie.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Provider> Providers { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<PlanYear> PlanYears { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<PlanNetworkTier> PlanNetworkTiers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Provider>()
                .HasIndex(p => p.Npi);

            modelBuilder.Entity<Address>()
                .HasIndex(a => new { a.City, a.State });
        }
    }
}