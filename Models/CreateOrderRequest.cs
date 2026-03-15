namespace myclawcode.Models;

public class CreateOrderRequest
{
    public string UserId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
