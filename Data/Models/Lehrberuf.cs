namespace Einschreibebogen.Data.Models
{
    public class Lehrberuf
    {
        public int ID { get; set; }
        public Richtung richtungID { get; set; }
        public bool HeimPlatz { get; set; }
    }
}
