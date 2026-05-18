namespace AircraftApi.Models
{
    public class AircraftSpec
    {
        public int Id { get; set; }
        public string ClassName { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public string MaxSpeed { get; set; }
        public string Manufacturer { get; set; }
    }
}