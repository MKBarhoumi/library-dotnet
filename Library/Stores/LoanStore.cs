using System.Collections.Concurrent;
using Library.Models;

namespace Library.Stores;
public class LoanStore
{
    private readonly ConcurrentDictionary<long, Loan> _loans = new();

    private long _nextId = 0;
    public object SyncRoot { get; } = new();

    public List<Loan> GetAll()
    {
        return _loans.Values.OrderBy(loan => loan.Id).ToList();
    }

    public Loan? GetById(long id)
    {
        _loans.TryGetValue(id, out var loan);
        return loan;
    }

    public List<Loan> GetByMember(long memberId)
    {
        return _loans.Values.Where(loan => loan.MemberId == memberId).ToList();
    }

    public List<Loan> GetByBook(long bookId)
    {
        return _loans.Values.Where(loan => loan.BookId == bookId).ToList();
    }

    public Loan Create(long bookId, long memberId)
    {
        var id = Interlocked.Increment(ref _nextId);

        var loan = new Loan(id,bookId,memberId,DateTimeOffset.UtcNow,null);

        _loans[id] = loan;

        return loan;
    }

    public Loan? Return(long id)
    {
        if (!_loans.TryGetValue(id, out var existing))
            return null;

        var updated = existing with
        {
            ReturnedAt = DateTimeOffset.UtcNow
        };

        _loans[id] = updated;

        return updated;
    }

    public bool IsBookOnLoan(long bookId)
    {
        return _loans.Values.Any(loan => loan.BookId == bookId && loan.ReturnedAt == null );
    }

    public int CountActiveLoansForMember(long memberId)
    {
        return _loans.Values.Count( loan => loan.MemberId == memberId && loan.ReturnedAt == null);
    }
}