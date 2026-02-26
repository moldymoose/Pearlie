using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pearlie.Models
{
    public class Plan
    {
        public int Id { get; set; }

        [Required]
        public string PlanId { get; set; }
        [Required]
        public string PlanIdType { get; set; }

        public string MarketingName { get; set; }
        public string SummaryUrl { get; set; }
        public string MarketingUrl { get; set; }
        public string PlanContact { get; set; }

        public List<PlanYear> Years { get; set; } = new();

        public List<Provider> Providers { get; set; } = new();
        public List<PlanNetworkTier> NetworkTiers { get; set; } = new();

    }
}