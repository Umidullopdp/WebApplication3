namespace WebApplication3.Models
{
    public class Review
    {
        public int Id { get; set; } // Unique identifier for the review
        public int ProductId { get; set; } // Identifier for the product being reviewed
        public int UserId { get; set; } // Identifier for the user who wrote the review
        public string Content { get; set; } // Text content of the review
        public int Rating { get; set; } // Rating given by the user (e.g., 1 to 5 stars)
       
    }
}
