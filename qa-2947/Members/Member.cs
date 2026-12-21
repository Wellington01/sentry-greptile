namespace Club.Members;

public class Member
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly RenewsOn { get; set; }
    public void Renew(int months, decimal fee)
    {
        RenewsOn = RenewsOn.AddMonths(months);
        Balance -= fee;
    }
}
