using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public class BookRepository : IBookRepository
{
    private readonly string _connectionString;

    public BookRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        var books = new List<Book>();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT BookID, OwnerID, Title, Author, ISBN, Description, GenreID, CreatedAt FROM Books WHERE DeletedAt IS NULL",
            conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            books.Add(MapBook(reader));

        return books;
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT BookID, OwnerID, Title, Author, ISBN, Description, GenreID, CreatedAt FROM Books WHERE BookID = @id AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapBook(reader) : null;
    }

    public async Task<int> CreateAsync(CreateBookRequest request, int OwnerId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var genreId = request.GenreId is null or 0 ? (object)DBNull.Value : request.GenreId;
        using var cmd = new SqlCommand("""
            INSERT INTO Books (OwnerID, Title, Author, ISBN, Description, GenreID)
            OUTPUT INSERTED.BookID
            VALUES (@owner, @title, @author, @isbn, @desc, @genre)
            """, conn);
        cmd.Parameters.AddWithValue("@owner", OwnerId);
        cmd.Parameters.AddWithValue("@title", request.Title);
        cmd.Parameters.AddWithValue("@author", (object?)request.Author ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@isbn", (object?)request.Isbn ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@desc", (object?)request.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genre", genreId);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(int bookId, UpdateBookRequest request)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        // COALESCE: only fields provided (non-null) in the payload are changed.
        // GenreID special: null = don't change, 0 = clear (set NULL), 1-7 = set value.
        using var cmd = new SqlCommand("""
            UPDATE Books
            SET Title       = COALESCE(@title, Title),
                Author      = COALESCE(@author, Author),
                ISBN        = COALESCE(@isbn, ISBN),
                Description = COALESCE(@desc, Description),
                GenreID     = CASE WHEN @genreProvided = 0 THEN GenreID
                                   WHEN @genre = 0         THEN NULL
                                   ELSE @genre END
            WHERE BookID = @id AND DeletedAt IS NULL
            """, conn);
        cmd.Parameters.AddWithValue("@title", (object?)request.Title ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@author", (object?)request.Author ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@isbn", (object?)request.Isbn ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@desc", (object?)request.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genreProvided", request.GenreId.HasValue ? 1 : 0);
        cmd.Parameters.AddWithValue("@genre", request.GenreId ?? 0);
        cmd.Parameters.AddWithValue("@id", bookId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IEnumerable<LibraryBookDto>> GetLibraryAsync(int userId)
    {
        var result = new List<LibraryBookDto>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("EXEC GetUserAndFriendsBooks @USERID", conn);
        cmd.Parameters.AddWithValue("@USERID", userId);
        using var r = await cmd.ExecuteReaderAsync();

        while (await r.ReadAsync())
        {
            result.Add(new LibraryBookDto(
              r.GetInt32(r.GetOrdinal("BookID")),
              r.GetString(r.GetOrdinal("BookTitle")),
              r.IsDBNull(r.GetOrdinal("BookAuthor"))      ? null : r.GetString(r.GetOrdinal("BookAuthor")),
              r.IsDBNull(r.GetOrdinal("BookISBN"))        ? null : r.GetString(r.GetOrdinal("BookISBN")),
              r.IsDBNull(r.GetOrdinal("BookDescription")) ? null : r.GetString(r.GetOrdinal("BookDescription")),
              r.IsDBNull(r.GetOrdinal("BookGenreID"))     ? 0    : r.GetInt32(r.GetOrdinal("BookGenreID")),
              r.GetInt32(r.GetOrdinal("BookOwnerID")),
              r.GetString(r.GetOrdinal("BookOwnerUsername")),
              r.IsDBNull(r.GetOrdinal("LoanStart"))          ? null : r.GetDateTime(r.GetOrdinal("LoanStart")),
              r.IsDBNull(r.GetOrdinal("LoanBorrowerID"))     ? null : r.GetInt32(r.GetOrdinal("LoanBorrowerID")),
              r.IsDBNull(r.GetOrdinal("LoanBorrowerUsername")) ? null : r.GetString(r.GetOrdinal("LoanBorrowerUsername"))
          ));
        }

        return result;
    }

    public async Task<LoanResult> LoanAsync(int bookId, int? borrowerId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        // Book must exist; grab its owner for the loan row.
        using var ownerCmd = new SqlCommand(
            "SELECT OwnerID FROM Books WHERE BookID = @id AND DeletedAt IS NULL",
            conn);
        ownerCmd.Parameters.AddWithValue("@id", bookId);
        var ownerObj = await ownerCmd.ExecuteScalarAsync();
        if (ownerObj is null) return LoanResult.NotFound;

        // Reject if there is already an open loan.
        using var openCmd = new SqlCommand(
            "SELECT COUNT(*) FROM Loans WHERE BookID = @id AND LoanEnd IS NULL",
            conn);
        openCmd.Parameters.AddWithValue("@id", bookId);
        if ((int)(await openCmd.ExecuteScalarAsync())! > 0) return LoanResult.AlreadyLoaned;

        using var insertCmd = new SqlCommand("""
            INSERT INTO Loans (BookID, OwnerID, BorrowerID)
            VALUES (@id, @owner, @borrower)
            """, conn);
        insertCmd.Parameters.AddWithValue("@id", bookId);
        insertCmd.Parameters.AddWithValue("@owner", (int)ownerObj);
        insertCmd.Parameters.AddWithValue("@borrower", (object?)borrowerId ?? DBNull.Value);
        await insertCmd.ExecuteNonQueryAsync();

        return LoanResult.Success;
    }

    public async Task<bool> ReturnLoanAsync(int bookId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "UPDATE Loans SET LoanEnd = SYSUTCDATETIME() WHERE BookID = @id AND LoanEnd IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", bookId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Book MapBook(SqlDataReader r) => new()
    {
        BookID      = r.GetInt32(0),
        OwnerID     = r.GetInt32(1),
        Title       = r.GetString(2),
        Author      = r.IsDBNull(3) ? null : r.GetString(3),
        ISBN        = r.IsDBNull(4) ? null : r.GetString(4),
        Description = r.IsDBNull(5) ? null : r.GetString(5),
        GenreId     = r.IsDBNull(6) ? 0    : r.GetInt32(6),
        CreatedAt   = r.GetDateTime(7)
    };
}
