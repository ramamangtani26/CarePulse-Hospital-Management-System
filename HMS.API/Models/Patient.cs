namespace HMS.API.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = "General";
        public string ContactNumber { get; set; } = string.Empty;
        public string Country { get; set; } = "India";
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
    }
}