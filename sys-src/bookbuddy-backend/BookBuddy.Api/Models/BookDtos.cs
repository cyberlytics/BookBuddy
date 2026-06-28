using System.Diagnostics.CodeAnalysis;

namespace BookBuddy.Api.Models;

public record Genre(int GenreId, string Name);

public record BookDto(
    int BookId,
    UserResponse Owner,
    string Title,
    string Author,
    string? Isbn,
    string? Description,
    int? GenreId,
    string? Cover,
    UserResponse? LoanTo,
    bool IsMarked
);

public record CreateBookRequest(
    string Title,
    string? Author,
    string? Isbn,
    string? Description,
    int? GenreId = null,
    string? Cover = null,
    bool IsMarked = false);

public record CreateBookResponse(int BookId);

public record UpdateBookRequest(
    string? Title,
    string? Author,
    string? Isbn,
    string? Description,
    int? GenreId = null,
    string? Cover = null,
    bool? IsMarked = null);

public record LoanRequest(int? UserId);
