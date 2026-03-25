using System.Text.Json;
using Pearlie.Data;
using Pearlie.Models;

public class DataImporter
{
    private readonly PearlieDbContext _db;
    private readonly HttpClient _http;
    private readonly IGeocodingService _geocoder;

    public DataImporter(PearlieDbContext db, HttpClient http, IGeocodingService geocoder)
    {
        _db = db;
        _http = http;
        _geocoder = geocoder;
    }

    public async Task ImportAsync()
    {
        _db.Database.EnsureDeleted();
        _db.Database.EnsureCreated();

        var json = await _http.GetStringAsync(
            "https://fl-d4h.dentaltotalhealth.com/healthcare-data/FL/providers_1.json"
        );

        var providers = JsonSerializer.Deserialize<List<Provider>>(json);
        if (providers == null) return;
        var floridaProviders = providers
            .Where(p => p.Addresses != null &&
                        p.Addresses.Any(a =>
                            a.State != null &&
                            a.State.Trim().Equals("FL", StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var allAddresses = floridaProviders
            .Where(p => p.Addresses != null)
            .SelectMany(p => p.Addresses!)
            .ToList();

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 4
        };

        await Parallel.ForEachAsync(allAddresses, options, async (addr, ct) =>
        {
            var parts = new List<string> { addr.Address_1 };

            if (!string.IsNullOrWhiteSpace(addr.Address_2))
                parts.Add(addr.Address_2);

            parts.Add(addr.City);
            parts.Add(addr.State);
            parts.Add(addr.Zip);

            var fullAddress = string.Join(", ", parts);

            var result = await _geocoder.GeocodeAsync(fullAddress);

            if (result.HasValue)
            {
                addr.Latitude = result.Value.lat;
                addr.Longitude = result.Value.lng;
            }
        });

        _db.Providers.AddRange(floridaProviders);
        await _db.SaveChangesAsync();
    }
}