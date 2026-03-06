using Microsoft.EntityFrameworkCore;
using Pearlie.Data;
using Pearlie.Interfaces;
using Pearlie.Models;

namespace Pearlie.Services
{
    public class ProviderService : IProviderService
    {
        private readonly PearlieDbContext _db;

        public ProviderService(PearlieDbContext db)
        {
            _db = db;
        }

        public List<Provider> GetProviders(string query)
        {
            return _db.Providers.Include(p => p.Name).Include(p => p.Addresses).ToList();
        }
    }
}