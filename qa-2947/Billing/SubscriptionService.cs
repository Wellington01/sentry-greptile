namespace Club.Billing;

public class SubscriptionService
{
    public void Prolong(Subscription subscription)
    {
        subscription.Extend(7, 1);
    }
}
