namespace OrderManagementSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public int UserId { get; set; }

        public User User { get; set; } = null!;
    }

}
