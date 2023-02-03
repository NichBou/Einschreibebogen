using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class EinschreibebogenModel
    {
        [Key]
        public int Id { get; set; }
        [ValidateComplexType]
        public SchuldatenModel Schuldaten { get; set; } = new();
        [ValidateComplexType]
        public BildungswegModel Bildungsweg { get; set; } = new();
        [ValidateComplexType]
        public LehrberufModel Lehrberuf { get; set; } = new();
        [ValidateComplexType]
        public ErziehungsberechtigterModel Erziehungsberechtigter { get; set; } = new();
        [ValidateComplexType]
        public PersoenlicheAngabenModel PersoenlicheAngaben { get; set; } = new();
        [ValidateComplexType]  
        public LehrbetriebModel Lehrbetrieb { get; set; } = new();
    }
}
