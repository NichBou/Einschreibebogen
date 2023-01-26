
using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class IBAModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Name zu lang!")]
        public string Name { get; set; }
    }
}
