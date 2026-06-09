------------------------------------------------------------
-- USERS
------------------------------------------------------------
CREATE TABLE Users (
    UserID INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    PasswordHash VARBINARY(256) NOT NULL,

    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    DeletedAt DATETIME2 NULL
);

-- A username must be unique only for active users.
CREATE UNIQUE INDEX UX_Users_Username_Active
ON Users(Username)
WHERE DeletedAt IS NULL;



------------------------------------------------------------
-- FRIENDSHIPS (symmetric, with history, no duplicates)
------------------------------------------------------------
CREATE TABLE Friendships (
    FriendshipID INT IDENTITY PRIMARY KEY,

    UserA INT NOT NULL,  -- UserA must always < UserB
    UserB INT NOT NULL,

    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    DeletedAt DATETIME2 NULL,
    DeletedBy INT NULL,

    -- Enforce symmetry: A < B
    CHECK (UserA < UserB),

    FOREIGN KEY (UserA) REFERENCES Users(UserID),
    FOREIGN KEY (UserB) REFERENCES Users(UserID),
    FOREIGN KEY (CreatedBy) REFERENCES Users(UserID),
    FOREIGN KEY (DeletedBy) REFERENCES Users(UserID)
);

-- Unique constraint applies only to active friendships.
CREATE UNIQUE INDEX UX_Friendships_Active
ON Friendships (UserA, UserB)
WHERE DeletedAt IS NULL;




------------------------------------------------------------
-- BOOKS
------------------------------------------------------------
CREATE TABLE Books (
    BookID INT IDENTITY PRIMARY KEY,
    OwnerID INT NOT NULL,

    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(200),
    ISBN NVARCHAR(20),
    Description NVARCHAR(MAX),

    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    DeletedAt DATETIME2 NULL,

    FOREIGN KEY (OwnerID) REFERENCES Users(UserID)
);



------------------------------------------------------------
-- LOANS (Loan history)
------------------------------------------------------------
CREATE TABLE Loans (
    LoanID INT IDENTITY PRIMARY KEY,
    BookID INT NOT NULL,
    OwnerID INT NOT NULL,
    BorrowerID INT NULL,

    LoanStart DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    LoanEnd DATETIME2 NULL,

    FOREIGN KEY (BookID) REFERENCES Books(BookID),
    FOREIGN KEY (OwnerID) REFERENCES Users(UserID),
    FOREIGN KEY (BorrowerID) REFERENCES Users(UserID)
);



------------------------------------------------------------
-- SESSIONS
------------------------------------------------------------
CREATE TABLE Sessions (
    SessionID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserID INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ExpiresAt DATETIME2 NOT NULL,

    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
