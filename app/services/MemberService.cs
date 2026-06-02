using library_api.dto.request;
using library_api.interfaces;
using library_api.model;

namespace library_api.services;

public class MemberService : IMemberService
{
    private static readonly List<Member> _members = new List<Member>();

    public IReadOnlyList<Member> GetAll()
        => _members.OrderBy(x => x.FullName).ToList();

    public Member? GetById(Guid id)
        => _members.FirstOrDefault(x => x.Id == id);

    public Member Add(CreateMemberRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ArgumentException("ФИО читателя не должно быть пустым.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email читателя не должен быть пустым.");

        var entity = new Member
        {
            Id = request.Id ?? Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            MembershipNumber = request.MembershipNumber.Trim()
        };

        _members.Add(entity);
        return entity;
    }

    public bool Delete(Guid id)
    {
        var entity = _members.FirstOrDefault(x => x.Id == id);
        if (entity is null) return false;
        _members.Remove(entity);
        return true;
    }
}
