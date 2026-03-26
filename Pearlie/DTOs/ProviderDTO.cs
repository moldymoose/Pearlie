using Pearlie.Models;

namespace Pearlie.DTOs;
public class ProviderDTO
{
    public int Id { get; set; }
    public string? Npi { get; set; }
    public string? Type { get; set; }
    public Name? Name { get; set; }
    public List<string>? Specialty { get; set; }
}