namespace WebApplication3.Models
{
    public class Category
    {

        public int Id { get; set; }
        public string Name { get; set; } // e.g., Electronics, Clothing, Home Appliances
        public string Description { get; set; } // Optional description of the category
        public string ImageUrl { get; set; } // Optional image URL for the category
        public int ParentCategoryId { get; set; } // For subcategories, if applicable   
    }
}
