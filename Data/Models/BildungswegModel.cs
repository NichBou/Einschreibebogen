using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class BildungswegModel
    {
        [Key]
        public int Id { get; set; }
        [ValidateComplexType]
        public LetzteSchuleModel LetzteSchule { get; set; } = new();
        [Required]
        public DateTime Schuljahr { get; set; }
        [Required]
        public DateTime MaturaAb { get; set; }
        [Required]
        public DateTime LehreAb { get; set; }
        [Required]
        public DateTime Abschluss { get; set; }
    }
}
