namespace Restoran_task.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsPaid { get; set; } = false;
    public bool IsCompleted { get; set; } = false;
    public Customer Customer { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
}