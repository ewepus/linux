namespace library_api.dto.request;

public record CreateMemberRequest
{
    public Guid? Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string MembershipNumber { get; init; } = string.Empty;
}
