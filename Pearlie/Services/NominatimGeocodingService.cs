using System.Text.Json;

public class NominatimGeocodingService : IGeocodingService
{
    private readonly HttpClient _http;

    public NominatimGeocodingService(HttpClient http)
    {
        _http = http;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("PearlieApp/1.0");
    }

    public async Task<(double latitude, double longitude)?> GeocodeAsync(string address)
    {
        // url points to phil's containerized instance of Nominatim
        var url =
            "http://geo.moldymoose.com/search" +
            $"?q={Uri.EscapeDataString(address)}&format=json&limit=1";

        var json = await _http.GetStringAsync(url);

        var results = JsonSerializer.Deserialize<List<Result>>(json);

        var first = results?.FirstOrDefault();
        if (first == null) return null;

        return (
            double.Parse(first.lat, System.Globalization.CultureInfo.InvariantCulture),
            double.Parse(first.lon, System.Globalization.CultureInfo.InvariantCulture)
        );
    }

    private class Result
    {
        public string lat { get; set; }
        public string lon { get; set; }
    }
}