using Microsoft.EntityFrameworkCore;
using Pearlie.Data;
using Pearlie.DTOs;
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

        public List<Provider> GetProviders(ProviderSearchRequest request)
        {
            var query = _db.Providers
                .Include(p => p.Name)
                .Include(p => p.Addresses)
                .AsQueryable();

            if (!string.IsNullOrEmpty(request.State))
            {
                query = query.Where(p => p.Addresses.Any(a => a.State == request.State));
            }

            return query.ToList();
        }
    }
}