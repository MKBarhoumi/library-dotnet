using Library.Models;
using Library.Services;

namespace Library.Endpoints;
public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBookEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");

        group.MapGet("/", (BookService service) =>
        {
            return Results.Ok(service.GetAll());
        });

        group.MapGet("/{id:long}", (long id, BookService service) =>
        {
            return Results.Ok(service.GetById(id));
        });

        group.MapPost("/", (NewBook request, BookService service) =>
        {
            var book = service.Create(request);

            return Results.Created(
                $"/api/books/{book.Id}",
                book);
        });

        group.MapPut("/{id:long}",
            (long id, NewBook request, BookService service) =>
            {
                return Results.Ok(service.Update(id, request));
            });

        group.MapDelete("/{id:long}",
            (long id, BookService service) =>
            {
                service.Delete(id);
                return Results.NoContent();
            });

        return app;
    }
}
