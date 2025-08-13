using System;

namespace WebApplication3.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime DateTime { get; set; } = new(); // Default to current date and time
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } // e.g., Pending, Completed, Cancelled
       // public List<OrderItem> OrderItems { get; set; } // Navigation property for order items
    }
}
