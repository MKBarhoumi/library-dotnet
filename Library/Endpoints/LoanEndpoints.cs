using Library.Models;
using Library.Services;

namespace Library.Endpoints;
public static class LoanEndpoints
{
    public static IEndpointRouteBuilder MapLoanEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/loans").WithTags("Loans");

        group.MapGet("/", (LoanService service) =>
        {
            return Results.Ok(service.GetAll());
        });

        group.MapPost("/", (NewLoan request, LoanService service) =>
        {
            var loan = service.Borrow(request);

            return Results.Created( $"/api/loans/{loan.Id}", loan);
        });

        group.MapPost("/{id:long}/return",
            (long id, LoanService service) =>
            {
                return Results.Ok(service.GiveBack(id));
            });

        return app;
    }
}