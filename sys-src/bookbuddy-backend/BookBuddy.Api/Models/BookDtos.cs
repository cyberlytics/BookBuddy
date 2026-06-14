using System.Diagnostics.CodeAnalysis;

namespace BookBuddy.Api.Models;

// OwnerId is in the payload because there is no auth yet; once sessions exist
// it must be derived from the authenticated user instead.
public record Genre(int GenreId, string Name);

public record CreateBookRequest(
    int OwnerId,
    string Title,
    string? Author,
    string? Isbn,
    string? Description,
    int? GenreId = null);

public record CreateBookResponse(int BookId);

public record UpdateBookRequest(
    string? Title,
    string? Author,
    string? Isbn,
    string? Description,
    int? GenreId = null);

public record LoanRequest(int? UserId);

[ExcludeFromCodeCoverage]
public record LibraryBookResponse(
    int BookId,
    int OwnerId,
    string Username,
    string Title,
    string? Author,
    string? Isbn,
    int? LoanedToId,
    string? LoanedToUsername);
