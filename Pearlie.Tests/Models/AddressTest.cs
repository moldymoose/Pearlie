using Pearlie.Models;
namespace Pearlie.Tests.Models;
public class AddressTest
{
    [Fact]
    public void TestAddressConstructor()
    {
        string address_1 = "201 BUSINESS PARK DR";
        string address_2 = "STE 101";
        string city = "RINCON";
        string state = "GA";
        string zip = "31326";
        string phone = "9128262273";

        Address address1 = new Address(address_1, city, state, zip, phone);
        // test overload for second address line
        Address address2 = new Address(address_1, address_2, city, state, zip, phone);

        // test first constructor for empty address_2 field
        Assert.Equal(address_1, address1.Address_1);
        Assert.Equal("", address1.Address_2);
        Assert.Equal(city, address1.City);
        Assert.Equal(state, address1.State);
        Assert.Equal(zip, address1.Zip);
        Assert.Equal(phone, address1.Phone);

        // test second constructor for non-empty address_2 field
        Assert.Equal(address_1, address2.Address_1);
        Assert.Equal(address_2, address2.Address_2);
        Assert.Equal(city, address2.City);
        Assert.Equal(state, address2.State);
        Assert.Equal(zip, address2.Zip);
        Assert.Equal(phone, address2.Phone);
    }
}