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

        // Apparently a parameterless constructor is required by the entity framework...?
        public Provider() { }

        public Provider(int id, string? npi, string? type, Name? name, List<Address>? addresses, List<string>? specialty)
        {
            Id = id;
            Npi = npi;
            Type = type;
            Name = name;
            Addresses = addresses;
            Specialty = specialty;
        }
    }
}