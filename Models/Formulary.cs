using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pearlie.Models
{
    public class Formulary
    {
        [Key]
        public string PlanId { get; set; } = "";
        public string DrugTier { get; set; } = "";
        public bool MailOrder { get; set; }

        public Plan Plan { get; set; } = null!;
    }
}