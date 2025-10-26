namespace Service.DTOs.Country
{
    public class CountryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Population { get; set; }
        public List<string> CityName { get; set; }
    }
}
