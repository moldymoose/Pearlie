namespace Pearlie.DTOs;

public class ProviderSearchRequest
{
    public string Address { get; set; }
    public double Range { get; set; } = 25;
}