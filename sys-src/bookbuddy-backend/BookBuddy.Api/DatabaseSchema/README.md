First version of the database schema.
With full history everywhere.
The friendship structure might require additional improvements.


Wir müssen uns überlegen, ob wir wirklich löschen wollen oder
nur als "deleted" markieren (Datenschutz und so...)


```sql
EXEC GetUserAndFriendsBooks @UserID = 2;
```

Beispiel-Aufruf in C# (ungetestet ChatGPT)
```csharp
using (var connection = new SqlConnection(connectionString))
using (var command = new SqlCommand("GetUserAndFriendsBooks", connection))
{
    command.CommandType = CommandType.StoredProcedure;
    command.Parameters.AddWithValue("@UserID", 2);

    connection.Open();
    using (var reader = command.ExecuteReader())
    {
        while (reader.Read())
        {
            var bookId = reader.GetInt32(reader.GetOrdinal("BookID"));
            var title = reader.GetString(reader.GetOrdinal("Title"));
            var ownerUsername = reader.GetString(reader.GetOrdinal("OwnerUsername"));
            // ... weitere Spalten
        }
    }
}
```
