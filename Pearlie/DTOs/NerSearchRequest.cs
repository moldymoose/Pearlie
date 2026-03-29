namespace Pearlie.DTOs;

public class NerSearchRequest
{
    public string? State { get; set; }
    public string? City { get; set; }
    public string? Zip { get; set; }
    public string? Specialty { get; set; }
    public string? ProviderType { get; set; }
    public string? Name { get; set; }
}
