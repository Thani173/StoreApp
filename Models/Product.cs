namespace StoreApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // one to many: the product belongs to one category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // one to one: the product has one detail
        public ProductDetail? Detail { get; set; }

        // many to many: the product has many tags
        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}
