namespace Club.Billing;

public class Subscription
{
    public decimal Total { get; set; }
    public decimal Taxes { get; set; }
    public void Extend(
        int days,
        int months
    )
    {
#if DEBUG
        Console.WriteLine("extending");
#endif
        Days += days + months * 30;
    }

    public int Days { get; set; }
}
