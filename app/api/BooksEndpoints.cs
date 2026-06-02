using library_api.dto.request;
using library_api.dto.response;
using library_api.interfaces;

namespace library_api.api;

public static class BooksEndpoints
{
    public static void MapBooksEndpoints(this WebApplication app)
    {
        app.MapGet("/api/books", (IBookService books) =>
        {
            var result = books.GetAll();
            return Results.Ok(result.Select(b => new BookResponse
            {
                Id = b.Id, Title = b.Title, Author = b.Author, Genre = b.Genre, Year = b.Year
            }));
        });

        app.MapGet("/api/books/{bookId:guid}", (Guid bookId, IBookService books) =>
        {
            var entity = books.GetById(bookId);
            return entity is null
                ? Results.NotFound(new ErrorResponse { Message = "Книга не найдена." })
                : Results.Ok(new BookResponse
                    { Id = entity.Id, Title = entity.Title, Author = entity.Author, Genre = entity.Genre, Year = entity.Year });
        });

        app.MapPost("/api/books", (CreateBookRequest body, IBookService books) =>
        {
            try
            {
                var created = books.Add(body);
                return Results.Created($"/api/books/{created.Id}", new BookResponse
                {
                    Id = created.Id, Title = created.Title, Author = created.Author, Genre = created.Genre, Year = created.Year
                });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new ErrorResponse { Message = ex.Message });
            }
        });

        app.MapDelete("/api/books/{bookId:guid}", (Guid bookId, IBookService books) =>
        {
            var deleted = books.Delete(bookId);
            return deleted
                ? Results.NoContent()
                : Results.NotFound(new ErrorResponse { Message = "Книга не найдена." });
        });
    }
}
