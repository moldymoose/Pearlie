using Microsoft.EntityFrameworkCore;
using Pearlie.Models;

namespace Pearlie.Data
{
    public class AppDbContext : DbContext
    {
        // The Constructor for our DB context
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<NetworkTier> NetworkTiers => Set<NetworkTier>();
        public DbSet<Formulary> Formularies => Set<Formulary>();
        public DbSet<PlanYear> PlanYears => Set<PlanYear>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Plan>()
                .HasOne(p => p.Formulary)
                .WithOne(f => f.Plan)
                .HasForeignKey<Formulary>(f => f.PlanId);
        }
    }
}