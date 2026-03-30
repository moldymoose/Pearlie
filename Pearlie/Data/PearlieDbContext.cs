using Microsoft.EntityFrameworkCore;
using Pearlie.Models;
using Pearlie.Data;

namespace Pearlie.Data;
public class PearlieDbContext : DbContext
{
    public DbSet<Provider> Providers { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Name> Names { get; set; }

    public PearlieDbContext(DbContextOptions<PearlieDbContext> options)
        : base(options)
    {
    }
}