using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class LehrberufModel
    {
        [Key]
        public int Id { get; set; }
        [ValidateComplexType]
        public RichtungModel Richtung { get; set; } = new();
        [Required]
        public bool Heimplatz { get; set; }
    }
}
