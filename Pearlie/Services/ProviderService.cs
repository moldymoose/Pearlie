using Microsoft.EntityFrameworkCore;
using Pearlie.Data;
using Pearlie.DTOs;
using Pearlie.Interfaces;

namespace Pearlie.Services
{
    public class ProviderService : IProviderService
    {
        private readonly PearlieDbContext _db;

        public ProviderService(PearlieDbContext db)
        {
            _db = db;
        }

        public List<AddressResultDTO> GetProviders(ProviderSearchRequest request)
        {
            var addresses = _db.Addresses
                .Include(a => a.Provider)
                    .ThenInclude(p => p.Name)
                .AsQueryable();

            if (!string.IsNullOrEmpty(request.State))
            {
                addresses = addresses.Where(a => a.State == request.State);
            }

            return addresses
                .Select(a => new AddressResultDTO 
                {
                    Id = a.Id,
                    Address_1 = a.Address_1,
                    Address_2 = a.Address_2,
                    City = a.City,
                    State = a.State,
                    Zip = a.Zip,
                    Phone = a.Phone,
                    Latitude = a.Latitude,
                    Longitude = a.Longitude,
                    Provider = new ProviderDTO
                    {
                        Id = a.Provider.Id,
                        Npi = a.Provider.Npi,
                        Type = a.Provider.Type,
                        Name = a.Provider.Name,
                        Specialty = a.Provider.Specialty
                    }
                })
                .ToList();
        }
    }
}