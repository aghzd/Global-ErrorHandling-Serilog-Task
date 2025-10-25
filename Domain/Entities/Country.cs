namespace Domain.Entities
{
    public class Country:BaseEntity
    {
        public string Name { get; set; }
        public int Population { get; set; }
        public ICollection<City> Cities { get; set; }
    }
}
