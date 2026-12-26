using System.Collections.Concurrent;
using Library.Models;

namespace Library.Stores;
public class BookStore
{
    private readonly ConcurrentDictionary<long, Book> _books = new();

    private long _nextId = 0;

    public List<Book> GetAll()
    {
        return _books.Values.OrderBy(book => book.Id).ToList();
    }

    public Book? GetById(long id)
    {
        _books.TryGetValue(id, out var book);
        return book;
    }

    public Book Create(NewBook request)
    {
        var id = Interlocked.Increment(ref _nextId);

        var book = new Book(id,request.Title,request.Author,request.Isbn,true );

        _books[id] = book;

        return book;
    }

    public Book? Update(long id, NewBook request)
    {
        if (!_books.TryGetValue(id, out var existing))
            return null;

        var updated = existing with
        {
            Title = request.Title,
            Author = request.Author,
            Isbn = request.Isbn
        };

        _books[id] = updated;

        return updated;
    }

    public bool Delete(long id)
    {
        return _books.TryRemove(id, out _);
    }

    public void SetAvailability(long id, bool available)
    {
        if (_books.TryGetValue(id, out var existing))
        {
            _books[id] = existing with
            {
                Available = available
            };
        }
    }
}