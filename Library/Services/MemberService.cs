using Library.Exceptions;
using Library.Models;
using Library.Stores;

namespace Library.Services;
public class MemberService
{
    private readonly MemberStore _members;
    public MemberService(MemberStore members)
    {
        _members = members;
    }

    public List<Member> GetAll()
    {
        return _members.GetAll();
    }

    public Member GetById(long id)
    {
        return _members.GetById(id) ?? throw new NotFoundException($"Member {id} was not found.");
    }

    public Member Create(NewMember request)
    {
        return _members.Create(request);
    }
}