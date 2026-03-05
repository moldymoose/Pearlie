using Xunit;
using Pearlie.Models;

namespace Pearlie.Tests.Models;

public class ProviderTest 
{
    // RNG
    Random random = new Random();

    [Fact]
    public void ProviderConstructor()
    {
        int npi = random.Next(1000, 9999);
        string type = "INDIVIDUAL";
        string name = "John Smith";
        string address = "1234 Apple St. New York New York";
        bool accepting = true;
        string specialty = "General Dentist";

        var Provider = new Provider(npi, type, name, address, accepting, specialty);

        Assert.Equal(npi, Provider.Npi);
        Assert.Equal(name, Provider.Name);
        Assert.Equal(address, Provider.Address);
        Assert.Equal(accepting, Provider.Accepting);
        Assert.Equal(specialty, Provider.Specialty);
    }
}