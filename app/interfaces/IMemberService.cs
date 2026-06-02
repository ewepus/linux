using library_api.dto.request;
using library_api.model;

namespace library_api.interfaces;

public interface IMemberService
{
    IReadOnlyList<Member> GetAll();
    Member? GetById(Guid id);
    Member Add(CreateMemberRequest request);
    bool Delete(Guid id);
}
