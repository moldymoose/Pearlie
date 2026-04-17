namespace Pearlie.DTOs;

public class ProviderSearchRequest
{
    // Location components
    public string? StreetNumber { get; set; }
    public string? StreetName { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }

    // Search filters
    public double? Range { get; set; }
    public string? ProviderType { get; set; }

    public string FullAddress
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(StreetNumber))
                parts.Add(StreetNumber);

            if (!string.IsNullOrWhiteSpace(StreetName))
                parts.Add(StreetName);

            var cityState = string.Join(", ",
                new[] { City, State }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

            if (!string.IsNullOrWhiteSpace(cityState))
                parts.Add(cityState);

            if (!string.IsNullOrWhiteSpace(Zip))
                parts.Add(Zip);

            return string.Join(", ", parts);
        }
    }
}