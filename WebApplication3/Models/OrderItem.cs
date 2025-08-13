namespace WebApplication3.Models
{
    public class OrderItem
    {
        public int Id { get; set; } // Unique identifier for the order item
        public int OrderId { get; set; } // Identifier for the associated order
        public int ProductId { get; set; } // Identifier for the product being ordered
        public int Quantity { get; set; } // Quantity of the product ordered
        public decimal Price { get; set; } // Price of the product at the time of order
        public string Status { get; set; } // e.g., Pending, Shipped, Delivered, Cancelled
        // Navigation properties can be added if needed, e.g.,
        // public Order Order { get; set; }
        // public Product Product { get; set; }
    }
}
