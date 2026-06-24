using System.Diagnostics.CodeAnalysis;

namespace BookBuddy.Api.Models;

[ExcludeFromCodeCoverage]
public record LibraryBookDto(
      int BookId,
      string Title,
      string? Author,
      string? Isbn,
      string? Description,
      int GenreId,
      int OwnerId,
      string OwnerUsername,
      DateTime? LoanStart,
      int? LoanBorrowerId,
      string? LoanBorrowerUsername
);
