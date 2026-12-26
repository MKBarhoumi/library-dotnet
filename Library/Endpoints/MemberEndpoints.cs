using Library.Models;
using Library.Services;

namespace Library.Endpoints;
public static class MemberEndpoints
{
    public static IEndpointRouteBuilder MapMemberEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/members") .WithTags("Members");

        group.MapGet("/", (MemberService service) =>
        {
            return Results.Ok(service.GetAll());
        });

        group.MapPost("/", (NewMember request, MemberService service) =>
        {
            var member = service.Create(request);

            return Results.Created( $"/api/members/{member.Id}", member);
        });

        return app;
    }
}