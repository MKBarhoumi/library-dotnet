using Library.Exceptions;
using Library.Models;
using Library.Stores;

namespace Library.Services;
public class BookService
{
    private readonly BookStore _books;
    private readonly LoanStore _loans;
    public BookService(BookStore books, LoanStore loans)
    {
        _books = books;
        _loans = loans;
    }

    public List<Book> GetAll()
    {
        return _books.GetAll();
    }

    public Book GetById(long id)
    {
        return _books.GetById(id) ?? throw new NotFoundException($"Book {id} was not found.");
    }

    public Book Create(NewBook request)
    {
        return _books.Create(request);
    }

    public Book Update(long id, NewBook request)
    {
        var existing = _books.GetById(id);

        if (existing is null) throw new NotFoundException($"Book {id} was not found.");

        return _books.Update(id, request)!;
    }

    public void Delete(long id)
    {
        var book = _books.GetById(id);

        if (book is null) throw new NotFoundException($"Book {id} was not found.");

        if (_loans.IsBookOnLoan(id)) throw new ConflictException("A borrowed book cannot be deleted.");

        _books.Delete(id);
    }
}