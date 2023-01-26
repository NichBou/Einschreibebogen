using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class ErziehungsberechtigterModel
    {
        [Key]
        public int Id { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public VerhaeltnisModel Verhaeltnis { get; set; }
        public AdresseModel Adresse { get; set; }
        public int MyProperty { get; set; }
    }
}
