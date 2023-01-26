namespace Einschreibebogen.Data.Models
{
    public class BildungswegModel
    {
        public int Id { get; set; }
        public LetzteSchuleModel LetzteSchule { get; set; }
        public DateOnly Schuljahr { get; set; }
        public DateOnly MaturaAb { get; set; }
        public DateOnly LehreAb { get; set; }
        public DateOnly Abschluss { get; set; }
    }
}
