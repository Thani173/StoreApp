namespace StoreApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Phone { get; set; }

        // one category has many products
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
