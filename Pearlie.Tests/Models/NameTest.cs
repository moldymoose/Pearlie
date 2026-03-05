using Pearlie.Models;
namespace Pearlie.Tests.Models;
public class NameTest
{
    [Fact]
    public void TestNameConstructor()
    {
        string last_name = "BAILY";
        string first_name = "JORDAN";
        string middle_name = "AAB";

        Name name = new Name(last_name, first_name, middle_name);
        Assert.Equal(last_name, name.Last);
        Assert.Equal(first_name, name.First);
        Assert.Equal(middle_name, name.Middle);
    }
}