namespace Pearlie.Tests.Models
{
    public class AddressTest
    {
        [Fact]
        public void TestAddressConstructor()
        {
            string address = "201 BUSINESS PARK DR";
            string address_2 = "STE 101";
            string city = "RINCON";
            string state = "GA";
            int zip = 31326;
            int phone = 9128262273;

            Address address1 = new Address(address, city, state, zip, phone);
            // test overload for second address line
            Address address2 = new Address(address, address_2, city, state, zip, phone);

            // test first constructor for empty address_2 field
            AssertEquals(address, address1.Address);
            AssertEquals("", address1.Address_2);
            AssertEquals(city, address1.City);
            AssertEquals(state, address1.State);
            AssertEquals(zip, address1.Zip);
            AssertEquals(phone, address1.Phone);

            // test second constructor for non-empty address_2 field
            AssertEquals(address, address2.Address);
            AssertEquals(address_2, address2.Address_2);
            AssertEquals(city, address2.City);
            AssertEquals(state, address2.State);
            AssertEquals(zip, address2.Zip);
            AssertEquals(phone, address2.Phone);
        }
    }
}