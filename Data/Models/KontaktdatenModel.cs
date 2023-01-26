using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class KontaktdatenModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "E-Mail zu lang!")]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string TelNummer { get; set; }
    }
}
