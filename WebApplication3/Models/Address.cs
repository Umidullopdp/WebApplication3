namespace WebApplication3.Models
{
    public class Address
    {
        public int Id { get; set; } // Unique identifier for the address
        public string Street { get; set; } // Street address
        public string City { get; set; } // City name
        public string State { get; set; } // State or province name
        public string PostalCode { get; set; } // Postal or ZIP code
        public string Country { get; set; } // Country name or code
        public string PhoneNumber { get; set; } // Optional phone number associated with the address
    }
}
