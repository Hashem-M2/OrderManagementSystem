namespace OrderManagementSystem.DTOs
{
    public class UpdateProductRequest
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
