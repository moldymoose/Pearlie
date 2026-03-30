public interface IGeocodingService
{
    // Task returns tuple of latitude and longitude
    public Task<(double latitude, double longitude)?> GeocodeAsync(string address);
}