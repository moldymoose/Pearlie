using Pearlie.Data;

namespace Pearlie.Services;

public class DataImporter
{
    private readonly AppDbContext _context;
    private readonly HttpClient _http;

    public DataImporter(AppDbContext context, HttpClient http)
    {
        _context = context;
        _http = http;
    }

    public async Task RunAsync()
    {
        // import logic here
    }
}