namespace Restoran_task.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrdertId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public bool isReady { get; set; } = false;
}