# BookBuddy — Claude Code Context

## Project

WAE 2026SS, OTH Amberg-Weiden, TeamRot.
Team: Frederike Adam, Thomas Götzl, Mattis Schulte, Nikolas Wegerer, Christoph Neumann.

Web app: users inventory physical books, share libraries with friends, track loans.

## Tech Stack

| Layer    | Tech                          |
|----------|-------------------------------|
| Backend  | ASP.NET Core 10, ADO.NET, REST JSON |
| Frontend | Vue.js 3, TypeScript, Vite    |
| DB       | Microsoft SQL Server 2022     |
| Infra    | Docker Compose                |

## Repository Layout

```
sys-src/
  bookbuddy-backend/
    BookBuddy.Api/
      Controllers/      # REST controllers
      Models/           # C# POCOs
      Repositories/     # ADO.NET data access (interface + impl)
      Infrastructure/   # DatabaseInitializer (runs schema on startup)
      DatabaseSchema/   # DatabaseSchema.Init.sql (embedded resource)
      Program.cs        # DI setup, middleware
  bookbuddy-frontend/
    BookBody/           # Vue 3 app (src/, router/, views/)
  docker-compose.yml    # only DB service; backend/frontend have own Dockerfiles
  .env                  # SA_PASSWORD etc. (gitignored)
  .env.example
sys-doc/                # LaTeX Fachkonzept + Techrep (do not edit)
```

## Domain Model

- **Eigentümer** (OwnerID on Book): permanent, never changes
- **Besitzer**: physically holds the book right now (= OwnerID unless loaned out)
- **Friendship**: symmetric, always stored with UserA < UserB
- **Loan**: BorrowerID nullable (NULL = lent to anonymous/external person)
- Soft-delete everywhere: `DeletedAt IS NULL` = active record

## DB Schema (full)

```sql
Users        (UserID, Username, PasswordHash, CreatedAt, DeletedAt)
Friendships  (FriendshipID, UserA, UserB, CreatedBy, CreatedAt, DeletedAt, DeletedBy)
Books        (BookID, OwnerID, Title, Author, ISBN, Description, CreatedAt, DeletedAt)
Loans        (LoanID, BookID, OwnerID, BorrowerID, LoanStart, LoanEnd)
Sessions     (SessionID GUID, UserID, CreatedAt, ExpiresAt)
```

Constraints: Username unique only if active. Friendship unique only if active. UserA < UserB enforced.

## Auth

Cookie-based sessions via `Sessions` table. No JWT. SessionID is a GUID.
Auth not yet implemented — build it as middleware/filter in ASP.NET Core.

## What Exists (as of 2026-06-07)

**Backend:**
- `BookController`: GET /books, GET /books/{id}
- `BookRepository` / `IBookRepository`: ADO.NET, raw SQL
- `DatabaseInitializer`: creates DB + runs schema SQL on startup (embedded resource)
- Pattern: constructor-inject `IConfiguration` for connection string `"Default"`

**Frontend:**
- Vue Router with 4 routes: `/`, `/borrowed`, `/own`, `/profil`
- Views: HomeView, BorrowedView, OwnView, ProfilView (all stubs)
- No API calls yet

**Missing:** Auth, UserController, FriendshipController, LoanController, ISBN lookup, frontend connected to backend.

## Use Cases — MoSCoW Priority

### MUST
- M-1: Login
- M-2: Add book (manual, Title required)
- M-3: View own library
- M-4: Add friend (search by username)
- M-5: View friend libraries

### SHOULD
- S-1: ISBN lookup (external API, auto-fill + cover)
- S-2: Book detail view
- S-3: Edit/delete book
- S-4: Search books (title, author, ISBN)
- S-5: Lend book (owner initiates)
- S-6: Borrow book (friend self-service, trust-based — no confirmation)
- S-7: Return book
- S-8: Friend list + manage requests
- S-9: End friendship
- S-10: Register

### COULD
- C-1: Reading status / wishlist
- C-2: Delete account
- C-3: Edit profile
- C-4: Share library externally
- C-5: Per-book visibility
- C-6: Friend nicknames

### WONT
- Ratings/recommendations, reservations/notifications

## Coding Conventions

- New controller → new file in `Controllers/`, new repository interface in `Repositories/`
- Always filter `DeletedAt IS NULL` in SQL
- Friendship queries: enforce `UserA < UserB` (`Math.Min`/`Math.Max` on the IDs)
- No ORM — raw ADO.NET only
- Session auth: check `Sessions` table, `ExpiresAt > GETUTCDATE()`
- Frontend API calls go to `http://localhost:5000` (dev) or relative path (prod via nginx)

## Running Locally

```bash
# DB
cd sys-src && docker compose up -d

# Backend
cd sys-src/bookbuddy-backend
dotnet run --project BookBuddy.Api

# Frontend
cd sys-src/bookbuddy-frontend/BookBody
npm install && npm run dev
```

Connection string in `sys-src/bookbuddy-backend/BookBuddy.Api/appsettings.Development.json`.
DB password in `sys-src/.env` (copy from `.env.example`).
