using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pearlie.Models
{
    public class Specialty
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [ForeignKey("ProviderId")]
        public Provider Provider { get; set; }

        [Required]
        public string Name { get; set; }
    }
}