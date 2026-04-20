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
        private readonly IGeocodingService _geocodingService;

        public ProviderService(PearlieDbContext db, IGeocodingService geocodingService)
        {
            _db = db;
            _geocodingService = geocodingService;
        }

        public async Task<List<AddressResultDTO>> GetProviders(ProviderSearchRequest request)
        {
            var query = _db.Addresses
                .Include(a => a.Provider)
                    .ThenInclude(p => p.Name)
                .AsQueryable();

            // Provider type filter
            if (request.ProviderTypeTerms.Any())
            {
                var terms = request.ProviderTypeTerms;

                query = query.Where(a =>
                    a.Provider.Specialty != null &&
                    a.Provider.Specialty.Any(s =>
                        terms.Any(t => s.ToLower().Contains(t))
                    )
                );
            }

            // Radius-based search
            if (request.Range.HasValue)
            {
                var geoResult = await _geocodingService.GeocodeAsync(request.FullAddress);

                if (!geoResult.HasValue)
                    return new List<AddressResultDTO>();

                var (searchLat, searchLong) = geoResult.Value;

                var addresses = await query
                    .Where(a => a.Latitude.HasValue && a.Longitude.HasValue)
                    .ToListAsync();

                return addresses
                    .Select(a =>
                    {
                        var distance = HaversineMiles(
                            searchLat,
                            searchLong,
                            a.Latitude!.Value,
                            a.Longitude!.Value
                        );

                        return new { a, distance };
                    })
                    .Where(x => x.distance <= request.Range.Value)
                    .OrderBy(x => x.distance)
                    .Select(x => MapToDTO(x.a, x.distance))
                    .ToList();
            }

            // City/State search
            if (!string.IsNullOrWhiteSpace(request.City))
            {
                query = query.Where(a =>
                    a.City != null &&
                    request.City != null &&
                    a.City.ToLower() == request.City.ToLower()
                );
            }

            if (!string.IsNullOrWhiteSpace(request.NormalizedState))
            {
                var state = request.NormalizedState;

                query = query.Where(a =>
                    a.State != null &&
                    a.State.ToUpper() == state
                );
            }

            var list = await query.ToListAsync();

            return list
                .Select(a => MapToDTO(a, null))
                .ToList();
        }

        // Mapping helper
        private static AddressResultDTO MapToDTO(Address a, double? distance)
        {
            return new AddressResultDTO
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
                Distance = distance,

                Provider = new ProviderDTO
                {
                    Id = a.Provider.Id,
                    Npi = a.Provider.Npi,
                    Type = a.Provider.Type,

                    // If Name is an entity, you may need to adjust this:
                    Name = a.Provider.Name, 

                    Specialty = a.Provider.Specialty
                }
            };
        }
        // Helper function for degreys to radians adn haversine distance calculation
        private static double DegToRad(double deg) => deg * Math.PI / 180;
        private static double HaversineMiles(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 3958.8; // Earth radius in miles

            var dLat = DegToRad(lat2 - lat1);
            var dLon = DegToRad(lon2 - lon1);

            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegToRad(lat1)) *
                Math.Cos(DegToRad(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }
    }
}