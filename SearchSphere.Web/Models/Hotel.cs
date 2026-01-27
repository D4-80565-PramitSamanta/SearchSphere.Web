namespace SearchSphere.Web.Models
{
    public class Hotel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string City { get; set; }
        public decimal PricePerNight { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; }
        public List<string> Amenities { get; set; } = new();
    }
}
