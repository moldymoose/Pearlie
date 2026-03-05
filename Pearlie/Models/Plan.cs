namespace Pearlie.Models
{
    public class Plan
    {
        public string Plan_id { get; private set; }
        public string Marketing_name { get; private set; }

        public Plan (string plan_id, string marketing_name)
        {
            Plan_id = plan_id;
            Marketing_name = marketing_name;
        }
    }
}