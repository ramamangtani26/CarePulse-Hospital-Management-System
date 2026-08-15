namespace HMS.API.Models
{
    public class Billing
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Partial
        public DateTime DateIssued { get; set; } = DateTime.UtcNow;
    }
}