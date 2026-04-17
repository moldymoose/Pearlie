using Microsoft.EntityFrameworkCore;
using Pearlie.Data;
using Pearlie.DTOs;
using Pearlie.Interfaces;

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
            // gets geolocation for request address
            var geoResult = await _geocodingService.GeocodeAsync(request.FullAddress);
            // if no geolocation exists return empty list
            if (!geoResult.HasValue)
                return new List<AddressResultDTO>();

            // store latitude and longitude from result
            var (searchLat, searchLong) = geoResult.Value;

            // build list of addresses from databse
            var addresses = await _db.Addresses
                .Include(a => a.Provider)
                    .ThenInclude(p => p.Name)
                .ToListAsync();

            // build new list of addresses that have geolocation data and incudles distance from target location
            // includes only addresses within distance
            var results = addresses
                .Where(a => a.Latitude.HasValue && a.Longitude.HasValue)
                .Select(a =>
                {
                    var distance = HaversineMiles(
                        searchLat,
                        searchLong,
                        a.Latitude.Value,
                        a.Longitude.Value
                    );

                    return new { a, distance };
                })
                .Where(x => x.distance <= request.Range)
                // new list is of ADdressResult DTOs rather than straight addresses
                .Select(x => new AddressResultDTO
                {
                    Id = x.a.Id,
                    Address_1 = x.a.Address_1,
                    Address_2 = x.a.Address_2,
                    City = x.a.City,
                    State = x.a.State,
                    Zip = x.a.Zip,
                    Phone = x.a.Phone,
                    Latitude = x.a.Latitude,
                    Longitude = x.a.Longitude,

                    Distance = x.distance,

                    // includes provider data
                    Provider = new ProviderDTO
                    {
                        Id = x.a.Provider.Id,
                        Npi = x.a.Provider.Npi,
                        Type = x.a.Provider.Type,
                        Name = x.a.Provider.Name,
                        Specialty = x.a.Provider.Specialty
                    }
                })
                // orders by distance
                .OrderBy(x => x.Distance)
                .ToList();

            return results;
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