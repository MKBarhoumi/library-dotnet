using System.ComponentModel.DataAnnotations;

namespace Library.Models;
public record NewMember(
    [property: Required]
    [property: RegularExpression(@".*\S.*")]
    string Name,

    [property: Required]
    [property: EmailAddress]
    string Email
);