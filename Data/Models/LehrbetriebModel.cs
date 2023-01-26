using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class LehrbetriebModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Name zu lang!")]
        public string Name { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Ausbildername zu lang!")]
        public string Ausbilder { get; set; }
        [Required]
        public AdresseModel Adresse { get; set; }
        [Required]
        public KontaktdatenModel Kontaktdaten { get; set; }
        [Required]
        public DateTime LehrzeitVon { get; set; }
        [Required]
        public DateTime LehrzeitBis { get; set; }
        [Required]
        // TODO: Set correct Vertragsnummer length (I dont know how long those are)    PS: STRING IS UNICODE its ok to write an umlaut
        [StringLength(20, ErrorMessage = "Vertragsnummer hat nicht die richtige Länge!")]
        public string Vertragsnummer { get; set; }
        [Required]
        public IBAModel IBA { get; set; }
    }
}
