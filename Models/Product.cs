namespace StoreApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // One-to-Many
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // One-to-One
        public ProductDetail? Detail { get; set; }

        // Many-to-Many
        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}