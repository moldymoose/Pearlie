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

    // allows different names for provider type to be pulled as sanitized db term
    public List<string> ProviderTypeTerms
    {
        get
        {
            if (string.IsNullOrWhiteSpace(ProviderType))
                return new List<string>();

            var input = ProviderType.Trim().ToLower();

            return input switch
            {
                "dentist" or "dentists" or "dental care provider" or "dental provider"
                    => new List<string> { "general dentist", "dentist" },

                "orthodontist" or "orthodontists" or "ortho" or "orthos"
                    => new List<string> { "orthodontist" },

                "endodontist" or "endodontists" or "root canal"
                    => new List<string> { "endodontist" },

                "oral surgeon" or "oral surgeons" or "surgeon" or "surgeons" or "oral surgery"
                    => new List<string> { "oral surgeon" },
                
                "periodontist" or "periodontists" or "gum specialist" or "gum specialists"
                    => new List<string> { "periodontist" },

                _ => new List<string> { input }
            };
        }
    }

    public string? NormalizedState
    {
        get
        {
            if (string.IsNullOrWhiteSpace(State))
                return null;

            var input = State.Trim().ToLower();

            return input switch
            {
                "alabama" => "AL",
                "alaska" => "AK",
                "arizona" => "AZ",
                "arkansas" => "AR",
                "california" => "CA",
                "colorado" => "CO",
                "connecticut" => "CT",
                "delaware" => "DE",
                "florida" => "FL",
                "georgia" => "GA",
                "hawaii" => "HI",
                "idaho" => "ID",
                "illinois" => "IL",
                "indiana" => "IN",
                "iowa" => "IA",
                "kansas" => "KS",
                "kentucky" => "KY",
                "louisiana" => "LA",
                "maine" => "ME",
                "maryland" => "MD",
                "massachusetts" => "MA",
                "michigan" => "MI",
                "minnesota" => "MN",
                "mississippi" => "MS",
                "missouri" => "MO",
                "montana" => "MT",
                "nebraska" => "NE",
                "nevada" => "NV",
                "new hampshire" => "NH",
                "new jersey" => "NJ",
                "new mexico" => "NM",
                "new york" => "NY",
                "north carolina" => "NC",
                "north dakota" => "ND",
                "ohio" => "OH",
                "oklahoma" => "OK",
                "oregon" => "OR",
                "pennsylvania" => "PA",
                "rhode island" => "RI",
                "south carolina" => "SC",
                "south dakota" => "SD",
                "tennessee" => "TN",
                "texas" => "TX",
                "utah" => "UT",
                "vermont" => "VT",
                "virginia" => "VA",
                "washington" => "WA",
                "west virginia" => "WV",
                "wisconsin" => "WI",
                "wyoming" => "WY",

                // for input > 2
                _ when input.Length == 2 => input.ToUpper(),

                _ => input.ToUpper() // not really sure why  gliner would allow anything else, but pray i guess
            };
        }
    }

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