namespace Einschreibebogen.Data.Models
{
    public class Bildungsweg
    {
        public int ID { get; set; }
        public LetzteSchule letzteSchule { get; set; }
        public DateOnly Schuljahr { get; set; }
        public DateOnly MaturaAb { get; set; }
        public DateOnly LehreAb { get; set; }
        public DateOnly Abschluss { get; set; }
    }
}
