namespace BookBuddy.Api.Models;

public record LibraryBookDto(
      int BookId,
      string Title,
      string? Author,
      string? Isbn,
      string? Description,
      int OwnerId,
      string OwnerUsername,
      DateTime? LoanStart,
      int? LoanBorrowerId,
      string? LoanBorrowerUsername
);
