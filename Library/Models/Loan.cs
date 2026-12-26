namespace Library.Models;

public record Loan(
    long Id,
    long BookId,
    long MemberId,
    DateTimeOffset LoanedAt,
    DateTimeOffset? ReturnedAt
);