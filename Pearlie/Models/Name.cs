using System.Text.Json.Serialization;

namespace Pearlie.Models
{
    public class Name
    {
        public int Id { get; set; }

        [JsonPropertyName("last")]
        public string? Last { get; init; }
        [JsonPropertyName("first")]
        public string? First { get; init; }
        [JsonPropertyName("middle")]
        public string? Middle { get; init; }

        public Name() { }

        public Name(string? last, string? first, string? middle)
        {
            Last = last;
            First = first;
            Middle = middle;
        }
    }
}