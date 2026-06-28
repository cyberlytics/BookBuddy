using System.Diagnostics.CodeAnalysis;

namespace BookBuddy.Api.Models;

[ExcludeFromCodeCoverage]
public class Book
{
    public int BookID { get; set; }
    public int OwnerID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? ISBN { get; set; }
    public string? Description { get; set; }
    public int GenreId { get; set; }
    public DateTime CreatedAt { get; set; }
}
