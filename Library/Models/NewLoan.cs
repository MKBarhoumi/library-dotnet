using System.ComponentModel.DataAnnotations;

namespace Library.Models;
public record NewLoan(
    [property: Range(1, long.MaxValue)]
    long BookId,

    [property: Range(1, long.MaxValue)]
    long MemberId
);