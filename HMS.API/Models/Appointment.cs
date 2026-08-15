namespace HMS.API.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientContact { get; set; } = string.Empty;
        public int PatientAge { get; set; } = 30;
        public string Country { get; set; } = "India";
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime PreferredDate { get; set; }
        public DateTime? ConfirmedDateTime { get; set; }
        public string Status { get; set; } = "Pending";
    }
}