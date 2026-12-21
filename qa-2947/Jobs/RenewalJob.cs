using Club.Members;

namespace Club.Jobs;

public class RenewalJob
{
    private readonly IMemberStore _store;

    public RenewalJob(IMemberStore store) => _store = store;

    public void Run(Guid memberId)
    {
        var member = _store.Get(memberId);
        member.Renew(1);
        _store.Save(member);
    }
}
