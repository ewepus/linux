using library_api.dto.request;
using library_api.model;

namespace library_api.interfaces;

public interface IBookService
{
    IReadOnlyList<Book> GetAll();
    Book? GetById(Guid id);
    Book Add(CreateBookRequest request);
    bool Delete(Guid id);
}
