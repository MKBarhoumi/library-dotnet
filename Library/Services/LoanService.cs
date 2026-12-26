using Library.Exceptions;
using Library.Models;
using Library.Stores;

namespace Library.Services;
public class LoanService
{
    private readonly LoanStore _loans;
    private readonly BookStore _books;
    private readonly MemberStore _members;
    public LoanService( LoanStore loans, BookStore books, MemberStore members)
    {
        _loans = loans;
        _books = books;
        _members = members;
    }
    public List<Loan> GetAll()
    {
        return _loans.GetAll();
    }

    public Loan Borrow(NewLoan request)
    {
        lock (_loans.SyncRoot)
        {
            var book = _books.GetById(request.BookId);

            if (book is null) throw new NotFoundException( $"Book {request.BookId} was not found.");

            var member = _members.GetById(request.MemberId);

            if (member is null) throw new NotFoundException( $"Member {request.MemberId} was not found.");

            if (_loans.IsBookOnLoan(request.BookId)) throw new ConflictException( "This book already has an active loan.");

            if (_loans.CountActiveLoansForMember(request.MemberId) >= 3) throw new ConflictException( "A member cannot have more than three active loans.");

            var loan = _loans.Create( request.BookId, request.MemberId );

            _books.SetAvailability(request.BookId, false);

            return loan;
        }
    }

    public Loan GiveBack(long loanId)
    {
        lock (_loans.SyncRoot)
        {
            var loan = _loans.GetById(loanId);

            if (loan is null)
                throw new NotFoundException(
                    $"Loan {loanId} was not found.");

            if (loan.ReturnedAt != null)
                throw new ConflictException(
                    "This loan has already been returned.");

            var returnedLoan = _loans.Return(loanId)!;

            _books.SetAvailability(loan.BookId, true);

            return returnedLoan;
        }
    }
}