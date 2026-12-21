namespace Club.Members;

public class Member
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly RenewsOn { get; set; }
    public void Renew(int months)
    {
        RenewsOn = RenewsOn.AddMonths(months);
    }
}
