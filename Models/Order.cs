namespace myclawcode.Models;

public class Order
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Created";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
