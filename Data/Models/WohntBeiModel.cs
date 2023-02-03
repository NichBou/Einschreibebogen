using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class WohntBeiModel
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(10, ErrorMessage = "Name zu lang!")]
        public string Name { get; set; }
    }
}
