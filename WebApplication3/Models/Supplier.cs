namespace WebApplication3.Models
{
    public class Supplier
    {
        public int Id { get; set; } // Unique identifier for the supplier
        public string Name { get; set; } // Name of the supplier
        public string ContactEmail { get; set; } // Email address for contacting the supplier
        public string PhoneNumber { get; set; } // Phone number of the supplier
        public string Address { get; set; } // Physical address of the supplier
        public string WebsiteUrl { get; set; } // Optional website URL for the supplier
        public string Description { get; set; } // Optional description of the supplier's business  
    }
}
