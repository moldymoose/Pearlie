namespace Pearlie.Models
{
    public class Provider
    {
        public string Npi { get; private set; }
        public string Type { get; private set; }
        public Name Name { get; private set; }
        public List<Address> Addresses { get; private set; }
        public bool Accepting { get; private set; }
        public string Specialty { get; private set; }
        public List<Plan> Plans { get; private set; }

        public Provider (string npi, string type, Name name, List<Address> addresses, bool accepting, string specialty, List<Plan> plans)
        {
            Npi = npi;
            Type = type;
            Name = name;
            Addresses = addresses;
            Accepting = accepting;
            Specialty = specialty;
            Plans = plans;
        }
    }
}