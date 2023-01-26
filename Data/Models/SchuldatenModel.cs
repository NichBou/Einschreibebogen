using System.ComponentModel.DataAnnotations;

namespace Einschreibebogen.Data.Models
{
    public class SchuldatenModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public bool Geburtsurkunde { get; set; }
        [Required]
        public bool Meldezettel { get; set; }
        [Required]
        public bool Staatsbuergerschaft { get; set; }
        [Required]
        public bool Vertrag { get; set; }
        [Required]
        public bool Zeugnisse { get; set; }
        [Required]
        public bool ECard { get; set; }
        [Required]
        public bool Vormundschaft { get; set; }
        [Required]
        public bool EduCard { get; set; }
        [Required]
        public bool KUS { get; set; }
        [Required]
        public bool KonVon { get; set; }
        [Required]
        public bool ClearBericht { get; set; }
        [Required]
        public bool Foerderplan { get; set; }
    }
}
