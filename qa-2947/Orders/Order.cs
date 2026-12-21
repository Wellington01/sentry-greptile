namespace Shop.Orders;

public class Order
{
    public Guid Id { get; set; }
    public DateTime PlacedAt { get; set; }
    public string Status { get; set; }
    public void Cancel(string reason)
    {
        Status = "cancelled";
        CancelReason = reason;
    }
}
