--EXEC GetUserLibrary @UserID = 2;

DROP PROCEDURE IF EXISTS GetUserLibrary;
GO

-- Returns the active books OWNED by @UserID, with current loan info (if any).
-- Used by GET /users/{userid}/library. Relies on the ActiveLoans view.
CREATE PROCEDURE GetUserLibrary
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.BookID,
        b.OwnerID,
        ou.Username           AS OwnerUsername,
        b.Title,
        b.Author,
        b.ISBN,
        l.BorrowerID          AS LoanedToId,
        bu.Username           AS LoanedToUsername
    FROM Books b
    INNER JOIN Users ou ON ou.UserID = b.OwnerID AND ou.DeletedAt IS NULL
    LEFT JOIN ActiveLoans l ON l.BookID = b.BookID
    LEFT JOIN Users bu ON bu.UserID = l.BorrowerID AND bu.DeletedAt IS NULL
    WHERE b.OwnerID = @UserID AND b.DeletedAt IS NULL
    ORDER BY b.BookID;
END;
GO
