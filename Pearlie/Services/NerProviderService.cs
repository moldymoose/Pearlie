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

    public List<AddressResultDTO> Search(NerSearchRequest request)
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

        var providers = query.ToList();

        // Map providers and their addresses to DTOs to avoid circular reference issues
        var results = new List<AddressResultDTO>();
        foreach (var provider in providers)
        {
            if (provider.Addresses != null)
            {
                foreach (var address in provider.Addresses)
                {
                    results.Add(new AddressResultDTO
                    {
                        Id = address.Id,
                        Address_1 = address.Address_1,
                        Address_2 = address.Address_2,
                        City = address.City,
                        State = address.State,
                        Zip = address.Zip,
                        Phone = address.Phone,
                        Latitude = address.Latitude,
                        Longitude = address.Longitude,
                        Distance = 0,
                        Provider = new ProviderDTO
                        {
                            Id = provider.Id,
                            Npi = provider.Npi,
                            Type = provider.Type,
                            Name = provider.Name,
                            Specialty = provider.Specialty
                        }
                    });
                }
            }
        }

        return results;
    }
}
