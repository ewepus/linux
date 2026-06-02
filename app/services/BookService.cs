using library_api.dto.request;
using library_api.interfaces;
using library_api.model;

namespace library_api.services;

public class BookService : IBookService
{
    private static readonly List<Book> _books = new List<Book>();

    public IReadOnlyList<Book> GetAll()
        => _books.OrderBy(x => x.Title).ToList();

    public Book? GetById(Guid id)
        => _books.FirstOrDefault(x => x.Id == id);

    public Book Add(CreateBookRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Название книги не должно быть пустым.");

        if (string.IsNullOrWhiteSpace(request.Author))
            throw new ArgumentException("Автор книги не должен быть пустым.");

        var entity = new Book
        {
            Id = request.Id ?? Guid.NewGuid(),
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Genre = request.Genre.Trim(),
            Year = request.Year
        };

        _books.Add(entity);
        return entity;
    }

    public bool Delete(Guid id)
    {
        var entity = _books.FirstOrDefault(x => x.Id == id);
        if (entity is null) return false;
        _books.Remove(entity);
        return true;
    }
}
