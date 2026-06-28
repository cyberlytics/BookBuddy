------------------------------------------------------------
-- USERS
------------------------------------------------------------
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserID       INT IDENTITY PRIMARY KEY,
        Username     NVARCHAR(50)   NOT NULL,
        PasswordHash VARBINARY(256) NOT NULL,
        DisplayName  NVARCHAR(100)  NULL,
        CreatedAt    DATETIME2      NOT NULL DEFAULT SYSUTCDATETIME(),
        DeletedAt    DATETIME2      NULL
    )
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE Name = N'DisplayName' AND Object_ID = Object_ID(N'dbo.Users')
)
BEGIN
    ALTER TABLE Users ADD DisplayName NVARCHAR(100) NULL
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.indexes
    WHERE name = 'UX_Users_Username_Active'
      AND object_id = OBJECT_ID('dbo.Users')
)
BEGIN
    CREATE UNIQUE INDEX UX_Users_Username_Active
    ON Users(Username)
    WHERE DeletedAt IS NULL
END
GO

------------------------------------------------------------
-- FRIENDSHIPS (symmetric, with history, no duplicates)
------------------------------------------------------------
IF OBJECT_ID('dbo.Friendships', 'U') IS NULL
BEGIN
    CREATE TABLE Friendships (
        FriendshipID INT      IDENTITY PRIMARY KEY,
        UserA        INT      NOT NULL, -- UserA must always < UserB
        UserB        INT      NOT NULL,
        CreatedBy    INT      NOT NULL,
        CreatedAt    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        DeletedAt    DATETIME2 NULL,
        DeletedBy    INT      NULL,

        CHECK (UserA < UserB),

        FOREIGN KEY (UserA)      REFERENCES Users(UserID),
        FOREIGN KEY (UserB)      REFERENCES Users(UserID),
        FOREIGN KEY (CreatedBy)  REFERENCES Users(UserID),
        FOREIGN KEY (DeletedBy)  REFERENCES Users(UserID)
    )
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.indexes
    WHERE name = 'UX_Friendships_Active'
      AND object_id = OBJECT_ID('dbo.Friendships')
)
BEGIN
    CREATE UNIQUE INDEX UX_Friendships_Active
    ON Friendships(UserA, UserB)
    WHERE DeletedAt IS NULL
END
GO

------------------------------------------------------------
-- GENRES
------------------------------------------------------------
IF OBJECT_ID('dbo.Genres', 'U') IS NULL
BEGIN
    CREATE TABLE Genres (
        GenreID INT          PRIMARY KEY,
        Name    NVARCHAR(100) NOT NULL
    )
END
GO

------------------------------------------------------------
-- BOOKS
------------------------------------------------------------
IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE Books (
        BookID      INT           IDENTITY PRIMARY KEY,
        OwnerID     INT           NOT NULL,
        Title       NVARCHAR(200) NOT NULL,
        Author      NVARCHAR(200) NULL,
        ISBN        NVARCHAR(20)  NULL,
        Description NVARCHAR(MAX) NULL,
        GenreID     INT           NULL,
        Cover       NVARCHAR(500) NULL,
        IsMarked    BIT           NOT NULL DEFAULT 0,
        CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        DeletedAt   DATETIME2     NULL,

        FOREIGN KEY (OwnerID) REFERENCES Users(UserID),
        FOREIGN KEY (GenreID) REFERENCES Genres(GenreID)
    )
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE Name = N'Cover' AND Object_ID = Object_ID(N'dbo.Books')
)
BEGIN
    ALTER TABLE Books ADD Cover NVARCHAR(500) NULL
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE Name = N'IsMarked' AND Object_ID = Object_ID(N'dbo.Books')
)
BEGIN
    ALTER TABLE Books ADD IsMarked BIT NOT NULL DEFAULT 0
END
GO


------------------------------------------------------------
-- LOANS
------------------------------------------------------------
IF OBJECT_ID('dbo.Loans', 'U') IS NULL
BEGIN
    CREATE TABLE Loans (
        LoanID     INT       IDENTITY PRIMARY KEY,
        BookID     INT       NOT NULL,
        OwnerID    INT       NOT NULL,
        BorrowerID INT       NULL,
        LoanStart  DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        LoanEnd    DATETIME2 NULL,

        FOREIGN KEY (BookID)     REFERENCES Books(BookID),
        FOREIGN KEY (OwnerID)    REFERENCES Users(UserID),
        FOREIGN KEY (BorrowerID) REFERENCES Users(UserID)
    )
END
GO

------------------------------------------------------------
-- SESSIONS
------------------------------------------------------------
IF OBJECT_ID('dbo.Sessions', 'U') IS NULL
BEGIN
    CREATE TABLE Sessions (
        SessionID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        UserID    INT       NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        ExpiresAt DATETIME2 NOT NULL,

        FOREIGN KEY (UserID) REFERENCES Users(UserID)
    )
END
GO
