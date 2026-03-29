using Microsoft.EntityFrameworkCore;
using Pearlie.Data;
using Pearlie.DTOs;
using Pearlie.Interfaces;
using Pearlie.Models;

namespace Pearlie.Services;

public class NerProviderService : INerProviderService
{
    private readonly PearlieDbContext _db;

    public NerProviderService(PearlieDbContext db)
    {
        _db = db;
    }

    public List<Provider> Search(NerSearchRequest request)
    {
        var query = _db.Providers
            .Include(p => p.Name)
            .Include(p => p.Addresses)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.State))
            query = query.Where(p => p.Addresses!.Any(a => a.State == request.State.ToUpper()));

        if (!string.IsNullOrEmpty(request.City))
            query = query.Where(p => p.Addresses!.Any(a => a.City!.ToUpper().Contains(request.City.ToUpper())));

        if (!string.IsNullOrEmpty(request.Zip))
            query = query.Where(p => p.Addresses!.Any(a => a.Zip == request.Zip));

        if (!string.IsNullOrEmpty(request.Specialty))
            query = query.Where(p => p.Specialty!.Any(s => s.ToUpper().Contains(request.Specialty.ToUpper())));

        if (!string.IsNullOrEmpty(request.ProviderType))
            query = query.Where(p => p.Type!.ToUpper().Contains(request.ProviderType.ToUpper()));

        if (!string.IsNullOrEmpty(request.Name))
        {
            var nameParts = request.Name.ToUpper().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in nameParts)
                query = query.Where(p =>
                    p.Name!.First!.ToUpper().Contains(part) ||
                    p.Name!.Last!.ToUpper().Contains(part));
        }

        return query.ToList();
    }
}
