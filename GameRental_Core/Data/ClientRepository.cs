using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using GameRental_Core.Models;

namespace GameRental_Core.Data;

// Таблица Clients
public class ClientRepository : RepositoryBase<Client>
{
    public ClientRepository(Database db) : base(db)
    {
    }

    protected override string TableName => "Clients";

    protected override string SelectSql => """
        SELECT Id, FullName, Phone,
               (SELECT COUNT(*) FROM Rentals WHERE ClientId = Clients.Id AND DateReturned IS NULL) AS GamesOut
        FROM Clients
        ORDER BY FullName
        """;

    protected override string InsertSql => "INSERT INTO Clients (FullName, Phone) VALUES ($name, $phone)";

    protected override string UpdateSql => "UPDATE Clients SET FullName = $name, Phone = $phone WHERE Id = $id";

    protected override string DuplicateMessage => "Клиент с таким телефоном уже есть.";

    protected override Client Read(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        FullName = reader.GetString(1),
        Phone = reader.GetString(2),
        GamesOut = reader.GetInt32(3)
    };

    protected override void FillParameters(SqliteCommand command, Client item)
    {
        command.Parameters.AddWithValue("$name", item.FullName);
        command.Parameters.AddWithValue("$phone", item.Phone);
    }

    // Поиск по имени или телефону
    public List<Client> Find(string text)
    {
        text = text.Trim();
        return GetAll()
            .Where(c => c.FullName.Contains(text, StringComparison.CurrentCultureIgnoreCase) || c.Phone.Contains(text))
            .OrderBy(c => c.FullName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
}
