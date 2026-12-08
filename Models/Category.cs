namespace StoreApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }
}