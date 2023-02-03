using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class ErziehungsberechtigterModel
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(50, ErrorMessage = "Vorname zu lang!")]
        public string Vorname { get; set; }
        [Required, StringLength(50, ErrorMessage = "nachname zu lang!")]
        public string Nachname { get; set; }
        [ValidateComplexType]
        public VerhaeltnisModel Verhaeltnis { get; set; } = new();
        [Required]
        public AdresseModel Adresse { get; set; } = new();
    }
}
