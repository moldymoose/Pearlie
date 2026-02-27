using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pearlie.Models
{
    public class NetworkTier
    {
        public int Id { get; set; }
        public string NetworkTierName { get; set; } = "";
        
        // Navigation Property
        public List<Plan> Plans { get; set; } = new();
    }
}