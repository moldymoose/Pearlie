using System.ComponentModel.DataAnnotations;

namespace Pearlie.Models
{
public class Provider
{
    public int Id { get; set; }
    public string Npi { get; set; }
    public string Type { get; set; }

    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }

    public string Accepting { get; set; }
    public DateTime LastUpdatedOn { get; set; }

    public List<Address> Addresses { get; set; } = new();
    public List<Specialty> Specialties { get; set; } = new();

    public List<Plan> Plans { get; set; } = new();
}
}