using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class PersoenlicheAngabenModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Vorname zu lang!")]
        public string Vorname { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Nachname zu lang!")]
        public string Nachname { get; set; }
        [Required]
        public GeschlechtModel Geschlecht { get; set; }
        [Required]
        [StringLength(maximumLength:10, MinimumLength = 10, ErrorMessage = "SV-Nummer hat nicht die richtige Länge!")]
        public string SVNummer { get; set; }
        [Required]
        public DateTime Geburtstag { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Geburtsort zu lang!")]
        public string Geburtsort { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Geburtsstaat zu lang!")]
        public string Geburtsstaat { get; set; }
        [Required]
        public AdresseModel Adresse { get; set; }
        [Required]
        public KontaktdatenModel Kontaktdaten { get; set; }
        [Required]

    }
}
