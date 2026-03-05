namespace Pearlie.Test.Models
{
    public class PlanTest
    {
        [Fact]
        public void TestPlanConstructor()
        {
            string plan_id = "30115FL0010001";
            string marketing_name = "30115FL0010001";

            Plan plan = new Plan(plan_id, marketing_name);
            AssertEquals(plan_id, plan.Plan_id);
            AssertEquals(marketing_name, plan.Marketing_name);
        }
    }
}