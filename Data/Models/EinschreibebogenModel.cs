using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class EinschreibebogenModel
    {
        [Key]
        public int Id { get; set; }
        public SchuldatenModel Schuldaten { get; set; }
        public BildungswegModel Bildungsweg { get; set; }
        public LehrberufModel Lehrberuf { get; set; }
        public ErziehungsberechtigterModel Erziehungsberechtigter { get; set; }
        
    }
}
