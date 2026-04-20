using System.Text.Json.Serialization;

namespace Pearlie.DTOs;

public class ProviderSearchRequest
{
    // Location components
    public string? Street_Number { get; set; }
    public string? Street_Name { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }

    // Search filters
    public double? Range { get; set; }
    [JsonPropertyName("provider_type")]
    public string? ProviderType { get; set; }

    public string FullAddress
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Street_Number))
                parts.Add(Street_Number);

            if (!string.IsNullOrWhiteSpace(Street_Name))
                parts.Add(Street_Name);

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