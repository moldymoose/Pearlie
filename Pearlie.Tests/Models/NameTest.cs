namespace Pearlie.Tests.Models
{
    public class NameTest
    {
        [Fact]
        public void TestNameConstructor()
        {
            string last_name = "BAILY";
            string first_name = "JORDAN";
            string middle_name = "AAB";

            Name name = new Name(last_name, first_name, middle_name);
            AssertEquals(last_name, name.Last_name);
            AssertEquals(first_name, name.First_name);
            AssertEquals(middle_name, name.Middle_name);
        }
    }
}