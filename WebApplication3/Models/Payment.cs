namespace WebApplication3.Models
{
    public class Payment
    {
        public int Id { get; set; } // Unique identifier for the payment
        public int OrderId { get; set; } // Identifier for the associated order
        public decimal Amount { get; set; } // Amount paid
        public string PaymentMethod { get; set; } // e.g., Credit Card, PayPal, etc.
        public string Status { get; set; } // e.g., Pending, Completed, Failed
    }
}
