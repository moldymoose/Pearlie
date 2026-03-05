namespace Pearlie.Models
{
    public class Provider
    {
        public int Npi { get; private set; }
        public string Type { get; private set; }
        public string Name { get; private set; }
        public string Address { get; private set; }
        public bool Accepting { get; private set; }
        public string Specialty { get; private set; }

        public Provider (int npi, string type, string name, string address, bool accepting, string specialty)
        {
            Npi = npi;
            Type = type;
            Name = name;
            Address = address;
            Accepting = accepting;
            Specialty = specialty;
        }
    }
}