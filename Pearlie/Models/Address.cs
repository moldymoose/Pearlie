using System.Text.Json.Serialization;

namespace Pearlie.Models
{
    public class Address
    {
        public int Id { get; set; }
        [JsonPropertyName("address")]
        public string? Address_1 { get; init; }
        [JsonPropertyName("address_2")]
        public string? Address_2 { get; init; }
        [JsonPropertyName("city")]
        public string? City { get; init; }
        [JsonPropertyName("state")]
        public string? State { get; init; }
        [JsonPropertyName("zip")]
        public string? Zip { get; init; }
        [JsonPropertyName("phone")]
        public string? Phone { get; init; }

        // Foreign key and navigational element
        public int ProviderId { get; set; }
        public Provider Provider { get; set; }

        // For geocoding
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public Address() { }

        public Address(string? address_1, string? city, string? state, string? zip, string? phone)
        {
            Address_1 = address_1;
            Address_2 = "";
            City = city;
            State = state;
            Zip = zip;
            Phone = phone;
        }

        public Address(string? address_1, string? address_2, string? city, string? state, string? zip, string? phone)
        {
            Address_1 = address_1;
            Address_2 = address_2;
            City = city;
            State = state;
            Zip = zip;
            Phone = phone;
        }
    } 
}