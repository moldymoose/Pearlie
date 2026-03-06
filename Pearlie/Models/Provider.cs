using System.Text.Json.Serialization;

namespace Pearlie.Models
{
    public class Provider
    {
        // primary key
        public int Id { get; set; }
        [JsonPropertyName("npi")]
        public string? Npi { get; init; }
        [JsonPropertyName("type")]
        public string? Type { get; init; }
        [JsonPropertyName("name")]
        public Name? Name { get; init; }
        [JsonPropertyName("addresses")]
        public List<Address>? Addresses { get; init; }
        [JsonPropertyName("specialty")]
        public List<string>? Specialty { get; init; }
    }
}