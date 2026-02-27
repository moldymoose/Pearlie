using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pearlie.Models
{
    public class Plan
    {
        // Keeps EF from assigning primary key
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string PlanId { get; set; }
        [Required]
        public string PlanIdType { get; set; }
        public string MarketingName { get; set; }
        public string SummaryUrl { get; set; }
        public string MarketingUrl { get; set; }
        public string PlanContact { get; set; }
        public DateTime LastUpdatedOn { get; set; }

        public Formulary Formulary { get; set; }
        public List<NetworkTier> NetworkTiers { get; set; } = new();
        // Even though plans only seem to have one year they show up as a list in the JSON
        public List<PlanYear> Years { get; set; } = new();
    }
}