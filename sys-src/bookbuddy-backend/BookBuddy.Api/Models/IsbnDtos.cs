namespace BookBuddy.Api.Models;

public record IsbnLookupResponse(string Title, string? Author, string Isbn, string? Cover);
