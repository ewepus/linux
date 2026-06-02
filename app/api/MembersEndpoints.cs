using library_api.dto.request;
using library_api.dto.response;
using library_api.interfaces;

namespace library_api.api;

public static class MembersEndpoints
{
    public static void MapMembersEndpoints(this WebApplication app)
    {
        app.MapGet("/api/members", (IMemberService members) =>
        {
            var result = members.GetAll();
            return Results.Ok(result.Select(m => new MemberResponse
            {
                Id = m.Id, FullName = m.FullName, Email = m.Email, MembershipNumber = m.MembershipNumber
            }));
        });

        app.MapGet("/api/members/{memberId:guid}", (Guid memberId, IMemberService members) =>
        {
            var entity = members.GetById(memberId);
            return entity is null
                ? Results.NotFound(new ErrorResponse { Message = "Читатель не найден." })
                : Results.Ok(new MemberResponse
                    { Id = entity.Id, FullName = entity.FullName, Email = entity.Email, MembershipNumber = entity.MembershipNumber });
        });

        app.MapPost("/api/members", (CreateMemberRequest body, IMemberService members) =>
        {
            try
            {
                var created = members.Add(body);
                return Results.Created($"/api/members/{created.Id}", new MemberResponse
                {
                    Id = created.Id, FullName = created.FullName, Email = created.Email, MembershipNumber = created.MembershipNumber
                });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new ErrorResponse { Message = ex.Message });
            }
        });

        app.MapDelete("/api/members/{memberId:guid}", (Guid memberId, IMemberService members) =>
        {
            var deleted = members.Delete(memberId);
            return deleted
                ? Results.NoContent()
                : Results.NotFound(new ErrorResponse { Message = "Читатель не найден." });
        });
    }
}
