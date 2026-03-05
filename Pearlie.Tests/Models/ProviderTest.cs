using Pearlie.Models;
namespace Pearlie.Tests.Models;
public class ProviderTest 
{
    [Fact]
    public void TestProviderConstructor()
    {
        string npi = "1700562584";
        string type = "INDIVIDUAL";
        Name name = new Name("BAILY", "JORDAN", "AAB");
        List<Address> addresses = new()
        {
            new Address("206 JOHNNY MERCER BLVD", "SAVANNAH", "GA", "31324", "9127563000"),
            // This second address will test the overloaded function that inputs the address_2 field
            new Address("201 BUSINESS PARK DR", "STE 101", "RINCON", "GA", "31326", "9128262273")
        };
        bool accepting = true;
        string specialty = "General Dentist";
        List<Plan> plans = new()
        {
            new Plan("30115FL0010001", "BlueDental Copayment Plan Q"),
            new Plan("30115FL0040001", "BlueDental Copayment Plan QF")
        };

        var provider = new Provider(npi, type, name, addresses, accepting, specialty, plans);

        Assert.Equal(npi, provider.Npi);
        Assert.Equal(name, provider.Name);
        Assert.Equal(addresses, provider.Addresses);
        Assert.Equal(accepting, provider.Accepting);
        Assert.Equal(specialty, provider.Specialty);
        Assert.Equal(plans, provider.Plans);
    }
}