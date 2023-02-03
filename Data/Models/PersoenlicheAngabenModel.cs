using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class PersoenlicheAngabenModel
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(50, ErrorMessage = "Vorname zu lang!")]
        public string Vorname { get; set; }
        [Required, StringLength(50, ErrorMessage = "Nachname zu lang!")]
        public string Nachname { get; set; }
        [ValidateComplexType]
        public GeschlechtModel Geschlecht { get; set; } = new();
        [Required, StringLength(maximumLength:10, MinimumLength = 10, ErrorMessage = "SV-Nummer hat nicht die richtige Länge!")]
        public string SVNummer { get; set; }
        [Required]
        public DateTime Geburtstag { get; set; }
        [Required, StringLength(50, ErrorMessage = "Geburtsort zu lang!")]
        public string Geburtsort { get; set; }
        [Required, StringLength(50, ErrorMessage = "Geburtsstaat zu lang!")]
        public string Geburtsstaat { get; set; }
        [Required]
        public AdresseModel Adresse { get; set; } = new();
        [Required]
        public KontaktdatenModel Kontaktdaten { get; set; } = new();
        [Required]
        public WohntBeiModel WohntBei { get; set; }
        [Required, StringLength(50, ErrorMessage = "Staatsbürgerschaft zu lang!")]
        public string Staatsbuergerschaft { get; set; }
        [Required, StringLength(50, ErrorMessage = "Religionsbekenntnis zu lang!")]
        public string Religion { get; set; }
        [Required, StringLength(50, ErrorMessage = "Erstsprache zu lang!")]
        public string Erstsprache { get; set; }
        [Required, StringLength(50, ErrorMessage = "Alltagssprache zu lang!")]
        public string Alltagssprache { get; set; }
    }
}
