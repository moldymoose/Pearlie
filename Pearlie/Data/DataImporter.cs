using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Pearlie.Models;

namespace Pearlie.Data;

public class DataImporter
{
    private readonly PearlieDbContext _db;
    private readonly HttpClient _http;

    public DataImporter(PearlieDbContext db)
    {
        _db = db;
        _http = new HttpClient();
    }

    public void Import()
    {
        // nukes the database before reimport
        _db.Database.EnsureDeleted();
        _db.Database.EnsureCreated();

        // Get json from url and deserialize providers to list
        var json = _http.GetStringAsync("https://fl-d4h.dentaltotalhealth.com/healthcare-data/FL/providers_1.json").Result;
        var providers = JsonSerializer.Deserialize<List<Provider>>(json);

        // add providers to database
        if (providers != null)
        {
            _db.Providers.AddRange(providers);
            _db.SaveChanges();
        }
    }
}