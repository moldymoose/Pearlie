namespace Pearlie.DTOs;

// Stores address information with provider DTO (so as to not have cyclic link between address -> provider -> address -> etc)
public class AddressResultDTO
{
    public int Id { get; set; }
    public string? Address_1 { get; set; }
    public string? Address_2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Phone { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public double? Distance { get; set; }

    public ProviderDTO Provider { get; set; } = null!;
}