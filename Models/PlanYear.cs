using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pearlie.Models
{
    public class PlanYear
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string PlanId { get; set; } = "";
        public Plan Plan { get; set; } = null!;
    }
}