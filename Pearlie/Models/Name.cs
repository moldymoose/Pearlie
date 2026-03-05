namespace Pearlie.Models
{
    public class Name
    {
        public string Last { get; private set; }
        public string First { get; private set; }
        public string Middle { get; private set; }

        public Name(string last, string first, string middle)
        {
            Last = last;
            First = first;
            Middle = middle;
        }
    }
}