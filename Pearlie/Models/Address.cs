namespace Pearlie.Models
{
    public class Address
    {
        public string Address_1 { get; private set; }
        public string Address_2 { get; private set; }
        public string City { get; private set; }
        public string State { get; private set; }
        public string Zip { get; private set; }
        public string Phone { get; private set; }

        public Address(string address_1, string city, string state, string zip, string phone)
        {
            Address_1 = address_1;
            Address_2 = "";
            City = city;
            State = state;
            Zip = zip;
            Phone = phone;
        }

        public Address(string address_1, string address_2, string city, string state, string zip, string phone)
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