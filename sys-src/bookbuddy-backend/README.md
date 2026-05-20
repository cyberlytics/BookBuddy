# BookBuddy Backend

ASP.NET Core Web API mit ADO.NET und MS SQL Server.

## Projektstruktur

```
BookBuddy.Api/
├── Controllers/        # API Endpoints
├── Models/             # Datenklassen
├── Repositories/       # Datenbankzugriff (ADO.NET)
├── Infrastructure/     # DatabaseInitializer (DB + Tabellen auto-erstellen)
├── appsettings.json
└── appsettings.Development.json   # Connection String für lokale Entwicklung
```

## Voraussetzungen

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/)

## Entwicklung

### 1. Umgebungsvariable setzen

`.env` Datei in `sys-src/` muss vorhanden sein:

```
SA_PASSWORD=BookBuddy@2026
```

### 2. Datenbank starten

```bash
cd sys-src
docker compose up -d
```

### 3. API starten

```bash
cd sys-src/bookbuddy-backend
dotnet run --project BookBuddy.Api
```

Die API läuft auf `http://localhost:5186`.  
Datenbank und Tabellen werden beim Start automatisch erstellt.

## API Endpoints

| Method | Route        | Beschreibung        |
|--------|--------------|---------------------|
| GET    | /books       | Alle Bücher         |
| GET    | /books/{id}  | Buch nach ID        |
