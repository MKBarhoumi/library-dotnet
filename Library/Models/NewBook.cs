using System.ComponentModel.DataAnnotations;

namespace Library.Models;
public record NewBook(
    [property: Required]
    [property: StringLength(200, MinimumLength = 1)]
    [property: RegularExpression(@".*\S.*")]
    string Title,

    [property: Required]
    [property: RegularExpression(@".*\S.*")]
    string Author,

    [property: Required]
    [property: RegularExpression(@"^\d{13}$")]
    string Isbn
);