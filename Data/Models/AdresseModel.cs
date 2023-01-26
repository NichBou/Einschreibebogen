using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class AdresseModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Straẞenname zu lang!")]
        public string Strasse { get; set; }
        [Required]
        [StringLength(20, ErrorMessage = "Nummer zu lange!")]
        public string Nr { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Ortsname zu lange!")]
        public string Ort { get; set; }
        [Required]
        [StringLength(10, ErrorMessage = "PLZ zu lange!")]
        public string PLZ { get; set; }
    }
}
