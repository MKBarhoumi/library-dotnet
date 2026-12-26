using System.Collections.Concurrent;
using Library.Models;

namespace Library.Stores;

public class MemberStore
{
    private readonly ConcurrentDictionary<long, Member> _members = new();

    private long _nextId = 0;

    public List<Member> GetAll()
    {
        return _members.Values.OrderBy(member => member.Id).ToList();
    }

    public Member? GetById(long id)
    {
        _members.TryGetValue(id, out var member);
        return member;
    }

    public Member Create(NewMember request)
    {
        var id = Interlocked.Increment(ref _nextId);

        var member = new Member(id,request.Name,request.Email);

        _members[id] = member;

        return member;
    }
}