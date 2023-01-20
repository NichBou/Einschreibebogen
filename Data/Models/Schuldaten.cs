using Microsoft.VisualBasic;

namespace Einschreibebogen.Data.Models
{
    public class Schuldaten
    {
        public int ID { get; set; }
        public bool Geburtsurkunde { get; set; }
        public bool Meldezettel { get; set; }
        public bool Staatsbuergerschaft { get; set; }
        public bool Vertrag { get; set; }
        public bool Zeugnisse { get; set; }
        public bool ECard { get; set; }
        public bool Vormundschaft { get; set; }
        public bool EduCard { get; set; }
        public bool KUS { get; set; }
        public bool KonVon { get; set; }
        public bool ClearBericht { get; set; }
        public bool Foerderplan { get; set; }
    }
}
