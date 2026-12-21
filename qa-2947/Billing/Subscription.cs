namespace Club.Billing;

public class Subscription
{
    public decimal Total { get; set; }
    public decimal Taxes { get; set; }
    public void Extend(
        int days,
        int months,
        bool prorate
    )
    {
#if DEBUG
        Console.WriteLine("extending");
#endif
        Days += days + months * 30;
        if (prorate) Days -= 1;
    }

    public int Days { get; set; }
}
