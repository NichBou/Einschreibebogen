using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class LehrberufModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public RichtungModel Richtung { get; set; }
        [Required]
        public bool Heimplatz { get; set; }
    }
}
